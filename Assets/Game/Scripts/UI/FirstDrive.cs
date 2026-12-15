using ProjectFreedom.Core;
using ProjectFreedom.Domain;
using ProjectFreedom.Input;
using ProjectFreedom.Vehicles;
using ProjectFreedom.Missions;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectFreedom.UI
{
    // Observe the same inputs and vehicle state as gameplay. Never capture or synthesize input.
    internal sealed class FirstDrive
    {
        readonly VehicleInteraction _cars;
        readonly RectTransform _panel;
        readonly Text _hint;
        readonly Button _toggle;
        int _step, _shown=-1;
        bool _touch;
        float _distance;
        Vector3 _start;
        readonly string[] _keys={"Walk with W A S D","Move the mouse to look around","Press Space to jump","Walk to the nearest car","Press E to get in","Hold W to drive","Slow down with S, then press E to exit"};
        readonly string[] _phone={"Slide the left stick to walk","Swipe on the right to look around","Tap Jump","Walk to the nearest car","Tap Use to get in","Hold the double up arrow to drive","Hold down to brake, then tap Exit"};
        public FirstDrive(Transform root,Transform pause,VehicleInteraction cars)
        {
            _cars=cars;
            var prefs=GameManager.Instance.CurrentSave.settings;
            _keys[5]=$"Hold {InputManager.DriveKey(prefs,0)} to drive";
            _keys[6]=$"Brake with {InputManager.DriveKey(prefs,1)}, then press E to exit";
            if (prefs.leftHandedTouch)
            {
                _phone[0]="Slide the right stick to walk";
                _phone[1]="Swipe on the left to look around";
            }
            _panel=UIBuilderHelper.CreatePanel(root,"DrivingLesson",new Color(.023f,.075f,.116f,.92f),
                new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(-237,-84),new Vector2(237,-16));
            _panel.GetComponent<Image>().raycastTarget=false;
            Sign.Add(_panel,"Vehicle",30);
            _hint=UIBuilderHelper.CreateText(_panel,"Hint","",18,TextAnchor.MiddleLeft,Color.white,
                Vector2.zero,Vector2.one,new Vector2(58,0),new Vector2(-8,0));
            _toggle=UIBuilderHelper.CreateButton(pause,"Lesson","",new Color(.06f,.4f,.54f),Toggle,41);
            SetActive(!GameManager.Instance.CurrentSave.settings.learnedBasics);
        }

        void Toggle()
        {
            SetActive(!_panel.gameObject.activeSelf);
            GameManager.Instance.SaveNow();
            GameManager.Instance.ResumeGame();
        }
        void SetActive(bool active)
        {
            _step=_cars.IsInVehicle ? 5 : 0;
            _shown=-1;
            _distance=0;
            _panel.gameObject.SetActive(active);
            _toggle.GetComponentInChildren<Text>().text=active ? "Skip driving lesson" : "Replay driving lesson";
            GameManager.Instance.CurrentSave.settings.learnedBasics=!active;
        }

        public void Tick(bool touch)
        {
            if(!_panel.gameObject.activeSelf || GameManager.Instance.State!=GameState.Playing || Time.timeScale==0) return;
            if(MissionManager.Instance?.ActiveMission!=null)
            {
                _panel.gameObject.SetActive(false);
                _toggle.gameObject.SetActive(false);
                return;
            }
            var input=InputManager.Instance;
            if(!input) return;
            if(_step<5 && _cars.IsInVehicle) _step=5;
            switch(_step)
            {
                case 0:
                    _distance+=input.MoveInput.magnitude*Time.deltaTime;
                    if(_distance>.32f) _step++;
                    break;
                case 1: if(input.LookDelta.sqrMagnitude>.01f) _step++; break;
                case 2: if(input.JumpPressed) _step++; break;
                case 3: if(_cars.NearbyVehicle) _step++; break;
                case 4: if(!_cars.NearbyVehicle) _step--; break;
                case 5:
                    if(!_cars.IsInVehicle) _step=3;
                    else if(_shown!=5) _start=_cars.CurrentVehicle.transform.position;
                    else if((_start-_cars.CurrentVehicle.transform.position).sqrMagnitude>25) _step++;
                    break;
                case 6:
                    if(!_cars.IsInVehicle)
                    {
                        SetActive(false);
                        GameManager.Instance.GraphicsAndAudio.PlaySfx("victory",.7f);
                        GameManager.Instance.SaveNow();
                        return;
                    }
                    break;
            }
            if(_shown==_step && _touch==touch) return;
            if(_shown>=0 && _step>_shown) GameManager.Instance.GraphicsAndAudio.PlaySfx("checkpoint",.52f);
            _shown=_step;
            _touch=touch;
            _hint.text=$"{_step+1} / 7    {(touch?_phone:_keys)[_step]}\n<size=14><color=#A8D6EE>Driving lesson     /     Skip from Pause</color></size>";
        }
    }
}
