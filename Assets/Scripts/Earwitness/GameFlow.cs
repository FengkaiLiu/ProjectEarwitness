// EARWITNESS《耳证》— M4 game flow for the tutorial level "声音工厂" (Chunk 7 M4, Chunk 5 教学关).
//  Intro      : the three booths call for help in turn (开场求救).
//  Investigate: press a booth button on the intercom, then WHO / HOW / CODE to ask that booth, or ACCUSE to name it as the AI.
//               The evidence-wipe bar fills over time; a wrong accusation makes it jump +10 points (Chunk 7).
//  Revealed   : correct accusation → the AI's monitor speaker powers down, witness 1 reacts, witness 2 gives the door code.
//  Door       : the keypad accepts the code (三五九零 = 3590) → the door swings open → closing narration → THE END.
//  Failed     : the bar reaches 100% → evidence gone; press any button to restart.
// Booth 3's voice really comes from the monitor speaker (M2); booths 1 and 2 speak from the figures.
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Earwitness
{
    public class GameFlow : MonoBehaviour
    {
        public static GameFlow Instance { get; private set; }

        public enum State { Intro, Investigate, Revealed, Door, Ended, Failed }

        [Header("Voices (booth 1, booth 2, booth 3 = monitor speaker)")]
        public AudioSource[] voices = new AudioSource[3];
        [Tooltip("Per booth, in order: open, who, how, code, end (booth 3 has no end line).")]
        public AudioClip[] booth1Lines, booth2Lines, booth3Lines;
        public AudioSource narrator;          // non-spatial
        public AudioClip narration;

        [Header("Evidence wipe")]
        [Range(0, 1)] public float startProgress = 0.05f;
        public float secondsToFull = 240f;
        public float wrongPenalty = 0.10f;
        public Transform barPivot;            // WipeProgressScreen/Bar_FillPivot (scale X = progress)
        public TextMesh percentText, statusText;

        [Header("Intercom + door")]
        public PressableButton[] boothButtons = new PressableButton[3];
        public Transform doorHinge;
        public float doorOpenDegrees = 95f;
        public TextMesh keypadDisplay;
        public string doorCode = "3590";
        public Transform alarmSpeaker;        // where the wrong-accusation alarm plays (progress screen)

        public State state { get; private set; }
        public float progress { get; private set; }

        int _selected = -1;                   // 0..2
        string _typed = "";
        Coroutine _speech, _intro;

        const int Who = 0, How = 1, Code = 2;

        void Awake() => Instance = this;
        void OnDestroy() { if (Instance == this) Instance = null; }

        void Start()
        {
            progress = startProgress;
            UpdateBar();
            SetKeypad("LOCKED");
            _intro = StartCoroutine(Intro());
        }

        void Update()
        {
            if (state == State.Intro || state == State.Investigate)
            {
                progress = Mathf.Min(1f, progress + Time.deltaTime * (1f - startProgress) / secondsToFull);
                UpdateBar();
                if (progress >= 1f) Fail();
            }
        }

        // ---------------------------------------------------------------- intro
        IEnumerator Intro()
        {
            state = State.Intro;
            Status("SOMEONE IS CALLING...");
            yield return new WaitForSeconds(1.5f);
            for (int b = 0; b < 3; b++)
            {
                yield return Say(b, 0);
                yield return new WaitForSeconds(0.6f);
            }
            if (state == State.Intro) { state = State.Investigate; Status("PRESS A BOOTH BUTTON TO TALK"); }
        }

        // ---------------------------------------------------------------- buttons
        public void OnButton(PressableButton b)
        {
            if (state == State.Failed || state == State.Ended) { Restart(); return; }
            switch (b.command)
            {
                case "booth": SelectBooth(b.value - 1); break;
                case "ask": Ask(b.value); break;
                case "accuse": Accuse(); break;
                case "key": Key(b.value); break;
            }
        }

        void SelectBooth(int i)
        {
            if (state == State.Intro)
            {
                if (_intro != null) StopCoroutine(_intro);
                StopAllVoices();
                state = State.Investigate;
            }
            _selected = i;
            for (int k = 0; k < boothButtons.Length; k++) if (boothButtons[k] != null) boothButtons[k].SetSelected(k == i);
            Status($"TALKING TO BOOTH {i + 1}");
        }

        void Ask(int q)
        {
            if (_selected < 0) { Status("SELECT A BOOTH FIRST"); Beep(ToneUtil.Denied); return; }
            if (_selected == 2 && state >= State.Revealed) { Status("BOOTH 3: NO RESPONSE"); return; }   // the AI is off
            int beat = 1 + q;
            if (state >= State.Revealed && q == Code && _selected == 1) beat = 4;                         // witness 2 repeats the code
            Play(Say(_selected, beat));
            Status($"BOOTH {_selected + 1}: {(q == Who ? "WHO ARE YOU?" : q == How ? "HOW DID YOU GET HERE?" : "DOOR CODE?")}");
        }

        void Accuse()
        {
            if (state != State.Investigate) { Status(state >= State.Revealed ? "ALREADY IDENTIFIED" : "WAIT..."); return; }
            if (_selected < 0) { Status("SELECT A BOOTH TO ACCUSE"); Beep(ToneUtil.Denied); return; }
            if (_selected == 2) { StartCoroutine(Reveal()); return; }
            progress = Mathf.Min(1f, progress + wrongPenalty);                     // 指错：进度跳升 10 个百分点
            UpdateBar();
            StopAllVoices();
            ToneUtil.PlayAt(ToneUtil.Alarm, alarmSpeaker != null ? alarmSpeaker.position : transform.position, 0.8f);
            Status($"WRONG! BOOTH {_selected + 1} IS HUMAN. WIPE +{Mathf.RoundToInt(wrongPenalty * 100)}%");
            if (progress >= 1f) Fail();
        }

        IEnumerator Reveal()
        {
            state = State.Revealed;
            StopAllVoices();
            Status("BOOTH 3 IDENTIFIED: AI AGENT");
            ToneUtil.PlayAt(ToneUtil.Shutdown, voices[2].transform.position, 1f);  // the speaker on the console dies
            yield return new WaitForSeconds(1.4f);
            Status("AI AGENT SHUT DOWN. WIPE STOPPED.");
            yield return Say(0, 4);                                                // 证人 1：那个声音……真的不是人？
            yield return new WaitForSeconds(0.5f);
            yield return Say(1, 4);                                                // 证人 2：它停了……密码是三五九零，快开门！
            SetKeypad("____");
            Status("ENTER THE CODE AT THE DOOR");
        }

        void Key(int k)
        {
            if (state < State.Revealed) { SetKeypad("LOCKED"); Beep(ToneUtil.Denied); return; }
            if (state != State.Revealed) return;
            if (k == 10) _typed = "";
            else if (k == 11) { CheckCode(); return; }
            else if (_typed.Length < 4) _typed += k.ToString();
            SetKeypad(_typed.PadRight(4, '_'));
            if (_typed.Length == 4) CheckCode();
        }

        void CheckCode()
        {
            if (_typed == doorCode) { StartCoroutine(OpenDoor()); return; }
            ToneUtil.PlayAt(ToneUtil.Denied, keypadDisplay != null ? keypadDisplay.transform.position : transform.position, 0.8f);
            SetKeypad("DENIED");
            _typed = "";
        }

        IEnumerator OpenDoor()
        {
            state = State.Door;
            SetKeypad("OPEN");
            ToneUtil.PlayAt(ToneUtil.Granted, keypadDisplay != null ? keypadDisplay.transform.position : transform.position, 0.8f);
            Status("DOOR UNLOCKED");
            if (doorHinge != null)
            {
                var from = doorHinge.localRotation;
                var to = from * Quaternion.Euler(0, doorOpenDegrees, 0);
                for (float t = 0; t < 1f; t += Time.deltaTime / 2.5f)
                {
                    doorHinge.localRotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0, 1, t));
                    yield return null;
                }
                doorHinge.localRotation = to;
            }
            yield return new WaitForSeconds(0.8f);
            if (narrator != null && narration != null)
            {
                narrator.clip = narration;
                narrator.Play();
                yield return new WaitWhile(() => narrator.isPlaying);
            }
            state = State.Ended;
            Status("THE END - PRESS ANY BUTTON TO PLAY AGAIN");
        }

        void Fail()
        {
            if (state == State.Failed) return;
            state = State.Failed;
            StopAllVoices();
            ToneUtil.PlayAt(ToneUtil.Alarm, alarmSpeaker != null ? alarmSpeaker.position : transform.position, 1f);
            Status("EVIDENCE WIPED - PRESS ANY BUTTON TO RETRY");
        }

        void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        // ---------------------------------------------------------------- audio
        IEnumerator Say(int booth, int beat)
        {
            var lines = booth == 0 ? booth1Lines : booth == 1 ? booth2Lines : booth3Lines;
            if (lines == null || beat >= lines.Length || lines[beat] == null || voices[booth] == null) yield break;
            StopAllVoices();
            var src = voices[booth];
            src.clip = lines[beat];
            src.Play();
            yield return new WaitWhile(() => src != null && src.isPlaying);
        }

        void Play(IEnumerator speech)
        {
            if (_speech != null) StopCoroutine(_speech);
            _speech = StartCoroutine(speech);
        }

        void StopAllVoices()
        {
            foreach (var v in voices) if (v != null) v.Stop();
        }

        void Beep(AudioClip c) => ToneUtil.PlayAt(c, Camera.main != null ? Camera.main.transform.position : transform.position, 0.4f);

        // ---------------------------------------------------------------- display
        void UpdateBar()
        {
            if (barPivot != null) { var s = barPivot.localScale; s.x = Mathf.Max(0.001f, progress); barPivot.localScale = s; }
            if (percentText != null) percentText.text = $"{Mathf.FloorToInt(progress * 100)}%";
        }

        void Status(string s)
        {
            if (statusText != null) statusText.text = s;
            Debug.Log("[Earwitness M4] " + s);
        }

        void SetKeypad(string s) { if (keypadDisplay != null) keypadDisplay.text = s; }
    }
}
