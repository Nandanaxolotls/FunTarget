namespace Curiologix
{
    using UnityEngine;
    using System.Collections;
    using UnityEngine.UI;
    using System.Collections.Generic;

    public class FortuneWheel : MonoBehaviour
    {
        public Animator arrowAnim;
        public GameObject popupWinerPanel;
        public Text popupWinertext;
        public Animator innerBallAnim;
        [Header("UI Properties")]
        public SpinGameManager spinGameManager;
        public Button spinButton;
        public Text coinsText, selectedText;
        public TimerForSpin timer4Spin;
        public const string COINS_COUNT = "COINS_COUNT";
        [Space(20)]
        [Header("Fortune Wheel Properties")]
        public Transform wheelToRotate;
        public Transform wheelPartsParent, lightsParent;

        public GameObject winParticles;
        public bool _isJoker;

        public List<Sprite> innersprites;


        int _selectReward, _coins, count = 0, cost = 300;
        AudioSource[] audSource;
        WheelPart[] wheelParts;
        DotLight[] lightObjs;
        Sprite[] dots = new Sprite[2];
        bool spinning;
        float anglePerReward, anglePerLight;

        public int rewardCount { get { return FortuneWheelConfig.Instance.prizes.Length; } }
        public int lightCount { get { return lightObjs.Length; } }
        public int Coins
        {
            get { return _coins; }
            set
            {
                _coins = value;
                coinsText.text = FortuneWheelConfig.GetValueFormated(_coins);
            }
        }
        public int SelectedReward
        {
            get
            {
                return _selectReward;
            }
            set
            {
                _selectReward = Mathf.Clamp(value, 0, FortuneWheelConfig.Instance.prizes.Length);
                if (spinning)
                {
                    selectedText.text = FortuneWheelConfig.GetValueFormated(FortuneWheelConfig.Instance.prizes[_selectReward]);
                }
                else
                {
                    selectedText.text = "";
                }
            }
        }
        public void onClickSpinNow()
        {
            //if (Coins >= cost)
            //{
              //  Coins -= cost;
              //  spinButton.interactable = false;
                StartSpin();
                innerBallAnim.enabled = true;
            //}
        }

        void Awake()
        {
            dots[0] = FortuneWheelConfig.Instance.illuminatiDots[0];
            dots[1] = FortuneWheelConfig.Instance.illuminatiDots[1];
            Coins = PlayerPrefs.GetInt(COINS_COUNT, 3000);
            timer4Spin.gameObject.SetActive(true);
            spinButton.onClick.AddListener(onClickSpinNow);
            spinning = false;
            anglePerReward = 360 / rewardCount;
            wheelParts = wheelPartsParent.GetComponentsInChildren<WheelPart>();
            for (int i = 0; i < rewardCount; i++)
            {
                wheelParts[i].transform.localEulerAngles = new Vector3(0, 0, (i * -anglePerReward));
            }
            lightObjs = lightsParent.GetComponentsInChildren<DotLight>();
            int lights = lightCount + 7;
            anglePerLight = 360 / lights;
            int objID = 0;
            for (int i = 0; i < lights; i++)
            {
                if (i >= 7 && i <= 13) continue;
                lightObjs[objID].transform.localEulerAngles = new Vector3(0, 0, (i * -anglePerLight));
                objID++;
            }
            audSource = new AudioSource[5];
            for (int i = 0; i < 5; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = false;
                audSource[i] = source;
            }
            AnimateWheel(true);
        }
        private void OnEnable()
        {
            innerBallAnim.enabled = false;
           spinGameManager.ShowLastResultsFromServer();
           
        }


   
        //public int targetToStopOn { get { return Random.Range(0, 12); } }
        public int targetToStopOn;//{ get { return 1; } }
        public int betpopupWinNumber;//{ get { return 1; } }
        public void StartSpin()
        {
            if (!spinning)
            {
                //  arrowAnim.enabled = true;
                spinGameManager.PlaySpinSound(true);
                float maxAngle = -360 * FortuneWheelConfig.Instance.speedMultiplier + targetToStopOn * anglePerReward;
                AnimateWheel(false);
                StartCoroutine(RotateWheel(FortuneWheelConfig.Instance.duration, maxAngle));
            }
        }
        IEnumerator RotateWheel(float time, float maxAngle)
        {
            spinning = true;
            float timer = 0.0f;
            float startAngle = wheelToRotate.transform.eulerAngles.z;
            maxAngle = maxAngle - startAngle;
            while (timer < time)
            {
                //to calculate rotation
                float angle = maxAngle * FortuneWheelConfig.Instance.animationCurve.Evaluate(timer / time);
                wheelToRotate.transform.eulerAngles = new Vector3(0.0f, 0.0f, angle + startAngle);
                timer += Time.deltaTime;
                yield return 0;
            }
            wheelToRotate.transform.eulerAngles = new Vector3(0.0f, 0.0f, maxAngle + startAngle);
            StartCoroutine(ShowHideParticles());
            StartCoroutine(IncrementCoroutine(coinsText, Coins + FortuneWheelConfig.Instance.prizes[SelectedReward], Coins));

        }

        public void SetInitialSegment(int segmentIndex)
        {
            // total segments
            int totalSegments = FortuneWheelConfig.Instance.prizes.Length;

            // angle per segment
            float anglePerReward = 360f / totalSegments;

            // Calculate the angle for this segment
            // Negative because Unity's rotation increases clockwise (depending on setup)
            float targetAngle = segmentIndex * anglePerReward;

            // Apply rotation
            wheelToRotate.transform.eulerAngles = new Vector3(0f, 0f, targetAngle);
        }


        void GivePrize()
        {
            //popupWinerPanel.SetActive(true);
            popupWinertext.text = "Number\n" + betpopupWinNumber.ToString();
           // arrowAnim.enabled = false;
            spinGameManager.PlaySpinSound(false);
            AnimateWheel(true);
            spinning = false;
            spinButton.interactable = Coins >= cost;
            Coins += FortuneWheelConfig.Instance.prizes[SelectedReward];
            SelectedReward = 0;
        }

        void ShowRandomFrameAndDisable(bool _isJoker)
        {


            // Play the clip from that point

            if (_isJoker)
            {
                innerBallAnim.GetComponent<SpriteRenderer>().sprite = innersprites[0];
            }
            else
            {
                int randomvalue = Random.Range(1, 3);
                innerBallAnim.GetComponent<SpriteRenderer>().sprite = innersprites[randomvalue];

            }
            // Pick a random point in the clip (0 to 1)


            // Force Animator to update so it visually jumps there
            // innerBallAnim.Update(0);

            // Now disable animator to freeze the pose
            innerBallAnim.enabled = false;
        }

        IEnumerator ShowHideParticles()
        {
            ShowRandomFrameAndDisable(_isJoker);

            // winParticles.gameObject.SetActive(true);
            spinGameManager.ResetBetTxt();
            //spinGameManager.SetBetCounttext();
           // arrowAnim.enabled = false;
            yield return new WaitForSeconds(2.5f);
            winParticles.gameObject.SetActive(false);
            GivePrize();
            spinGameManager.GetWinnerAmount();
            spinGameManager.ShowLastResultsFromServer();
            WalletManager.instance.LoadChipsFromServer();
            Debug.Log("Again Enable Bet");
         spinGameManager.winnerText.text = GameAPIs.GetUserWinChips().ToString();

           
            spinGameManager.cancelBetBtn.interactable = true;
        }
        private IEnumerator IncrementCoroutine(Text l, int targetValue, int startingValue = 0)
        {
            float time = 0;
            l.text = startingValue.ToString();
            float incrementTime = 1.5f;
            while (time < incrementTime)
            {
                yield return null;
                time += Time.deltaTime;
                float factor = time / incrementTime;
                l.text = FortuneWheelConfig.GetValueFormated((int)Mathf.Lerp(startingValue, targetValue, factor));
            }
            l.text = FortuneWheelConfig.GetValueFormated(targetValue);
            yield break;
        }
        internal void HitStart(SpriteRenderer sp)
        {
            PlayHitClip();
        }
        public void AnimateWheel(bool playAnim)
        {
            StopAllCoroutines();
            foreach (var item in lightObjs)
            {
                item.spRend.sprite = dots[0];
            }

            if (playAnim)
            {
                StartCoroutine(PlayAnimationWhenStationary(dots[0], dots[1]));
            }
            else
            {
                StartCoroutine(LightAnimDuringSpinning(0));
                StartCoroutine(LightAnimDuringSpinning(10));
                StartCoroutine(LightAnimDuringSpinning(20));

            }
        }

        IEnumerator PlayAnimationWhenStationary(Sprite sp1, Sprite sp2)
        {
            yield return new WaitForSeconds(0.2f);
            count++;
            for (int i = 0; i < lightObjs.Length; i++)
            {
                lightObjs[i].spRend.sprite = (i % 2 == 0) ? sp1 : sp2;
            }
            if (count < Random.Range(10, 30))
            {
                StartCoroutine(PlayAnimationWhenStationary(sp2, sp1));
            }
            else
            {
                StartCoroutine(SymetricLightMovement(0));
            }
        }
        IEnumerator LightAnimDuringSpinning(int index)
        {
            yield return new WaitForSeconds(0.05f);
            if (index < lightObjs.Length - 1)
            {
                lightObjs[index].spRend.sprite = dots[1];
                lightObjs[index + 1].spRend.sprite = dots[1];
                yield return new WaitForSeconds(0.1f);
                lightObjs[index].spRend.sprite = dots[0];
                lightObjs[index + 1].spRend.sprite = dots[0];
                StartCoroutine(LightAnimDuringSpinning(index + 2));
            }
            else
            {
                StartCoroutine(LightAnimDuringSpinning(0));
            }
        }
        IEnumerator SymetricLightMovement(int index)
        {
            if (index >= lightObjs.Length)
            {
                count = 0;
                StartCoroutine(PlayAnimationWhenStationary(dots[0], dots[1]));
            }
            else
            {
                lightObjs[index].spRend.sprite = dots[1];
                yield return new WaitForSeconds(0.05f);
                lightObjs[index].spRend.sprite = dots[0];
                yield return new WaitForSeconds(0.0f);
                StartCoroutine(SymetricLightMovement(index + 1));
            }
        }
        public void PlayHitClip()
        {
            for (int i = 0; i < audSource.Length; i++)
            {
                if (!audSource[i].isPlaying)
                {
                    audSource[i].clip = FortuneWheelConfig.Instance.tingSound;
                    audSource[i].Play();
                    break;
                }
            }
        }
        private void OnApplicationPause(bool pause)
        {
            if (pause)
            {
                PlayerPrefs.SetInt(COINS_COUNT, Coins);
                PlayerPrefs.Save();
            }
        }
        private static FortuneWheel _instance;
        public static FortuneWheel Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<FortuneWheel>();
                }
                return _instance;
            }
        }
    }
}