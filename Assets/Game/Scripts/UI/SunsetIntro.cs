using System.Collections;
using ProjectFreedom.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectFreedom.UI
{
    public sealed class SunsetIntro : MonoBehaviour
    {
        public int Percent { get; private set; } = 1;
        private RectTransform _fill, _glint;
        private Text _value, _caption;
        private CanvasGroup _fade;
        private float _progress = .01f;
        private GameManager _game;

        // Only sample the landscape, vehicle and wordmark. All of the printed UI is below v=.282.
        public static void Landscape(Transform parent,bool cover=false)
        {
            var frame = UIBuilderHelper.CreateFullStretchPanel(parent, "Sunset", new Color(.035f,.05f,.075f));
            frame.GetComponent<Image>().raycastTarget = false;
            var image = new GameObject("Valley", typeof(RawImage)).GetComponent<RawImage>();
            image.transform.SetParent(frame,false);
            image.raycastTarget = false;
            image.texture = Resources.Load<Texture2D>("SunsetValley");
            image.uvRect = new Rect(0,.283f,1,.717f);
            var rt = image.rectTransform;
            if (cover) frame.gameObject.AddComponent<RectMask2D>();
            rt.pivot = new Vector2(cover?.18f:.5f,1);
            var fit = image.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectRatio = 1672f / (941f * .717f);
            // Avoid cropping the logo or car on tablets with a tall content area.
            if (cover)
            {
                var holder=parent.GetComponent<RectTransform>();
                Canvas.ForceUpdateCanvases();
                cover=holder.rect.width>=holder.rect.height*1.76f;
                if (!cover) rt.pivot=new Vector2(.5f,.5f);
            }
            fit.aspectMode = cover ? AspectRatioFitter.AspectMode.EnvelopeParent : AspectRatioFitter.AspectMode.FitInParent;
            // FitInParent puts the top edge against the parent with this pivot.
        }

        public static void Begin(GameManager game)
        {
            var ui = new GameObject("SunsetIntro", typeof(Canvas));
            DontDestroyOnLoad(ui);
            var canvas = ui.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scale = ui.AddComponent<CanvasScaler>();
            scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution = new Vector2(1280,720);
            scale.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var intro = ui.AddComponent<SunsetIntro>();
            intro._game = game;
            intro.Build();
            intro.StartCoroutine(intro.Load());
        }

        private void Build()
        {
            _fade = gameObject.AddComponent<CanvasGroup>();
            _fade.blocksRaycasts = false;
            var back = UIBuilderHelper.CreateFullStretchPanel(transform,"Night",new Color(.025f,.041f,.063f));
            var safe = UIBuilderHelper.CreateFullStretchPanel(back,"Safe",Color.clear);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            var sky = UIBuilderHelper.CreatePanel(safe,"Art",Color.clear,Vector2.zero,Vector2.one,new Vector2(0,154),Vector2.zero);
            Landscape(sky);
            var rail = UIBuilderHelper.CreatePanel(safe,"Glass",new Color(.24f,.40f,.51f),new Vector2(.07f,0),new Vector2(.93f,0),new Vector2(0,75),new Vector2(0,106));
            var inner = UIBuilderHelper.CreatePanel(rail,"Bore",new Color(.021f,.086f,.134f),Vector2.zero,Vector2.one,Vector2.one*2,-Vector2.one*2);
            _fill = UIBuilderHelper.CreatePanel(inner,"Liquid",new Color(.01f,.58f,.94f),Vector2.zero,new Vector2(.01f,1),Vector2.zero,Vector2.zero);
            UIBuilderHelper.CreatePanel(_fill,"Glow",new Color(.15f,.97f,1,.7f),new Vector2(0,.35f),new Vector2(1,.61f),Vector2.zero,Vector2.zero);
            _glint = UIBuilderHelper.CreatePanel(_fill,"Current",new Color(.63f,1,1,.67f),Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
            UIBuilderHelper.CreatePanel(inner,"Reflection",new Color(.8f,.94f,1,.33f),new Vector2(0,.78f),new Vector2(1,.92f),Vector2.zero,Vector2.zero);
            _caption = UIBuilderHelper.CreateText(safe,"Stage","PROFILE READY",18,TextAnchor.MiddleLeft,Color.white,new Vector2(.07f,0),new Vector2(.7f,0),new Vector2(0,110),new Vector2(0,149));
            _value = UIBuilderHelper.CreateText(safe,"Percent","1%",32,TextAnchor.MiddleRight,new Color(.23f,.84f,1),new Vector2(.72f,0),new Vector2(.93f,0),new Vector2(0,110),new Vector2(0,153));
            UIBuilderHelper.CreateText(safe,"NowPlaying","ELECTRIC DREAMS     /     SCOTT BUCKLEY",14,TextAnchor.MiddleLeft,new Color(.66f,.73f,.81f),new Vector2(.07f,0),new Vector2(.9f,0),new Vector2(0,24),new Vector2(0,66));
        }

        private void Update()
        {
            float t = Mathf.Repeat(Time.unscaledTime * .96f,1);
            _glint.anchorMin = new Vector2(.92f*t,.14f);
            _glint.anchorMax = new Vector2(.92f*t+.08f,.7f+.17f*Mathf.Sin(19*t));
        }

        private void SetProgress(float p)
        {
            _progress = Mathf.Max(_progress,p);
            Percent = Mathf.FloorToInt(_progress * 100);
            _fill.anchorMax = new Vector2(Percent*.01f,1);
            _value.text = Percent + "%";
        }

        private IEnumerator Load()
        {
            yield return null;
            _caption.text = "PREPARING MENU";
            _game.EnterMainMenu();
            while (_game.SceneLoader.IsLoading)
            {
                float target = .12f + .82f * _game.SceneLoader.Progress;
                SetProgress(Mathf.MoveTowards(_progress,target,Time.unscaledDeltaTime*3));
                yield return null;
            }
            // Allow MainMenuUI.Start and the first layout pass to complete.
            _caption.text = "FINALIZING INTERFACE";
            while (_progress < .96f)
            {
                SetProgress(Mathf.MoveTowards(_progress,.96f,Time.unscaledDeltaTime*4.5f));
                yield return null;
            }
            yield return null;
            if (FindFirstObjectByType<MainMenuUI>() != null)
            {
                SetProgress(1f);
                _caption.text = "READY";
                yield return null;
            }
            while (_fade.alpha > 0)
            {
                _fade.alpha -= Time.unscaledDeltaTime * 3.5f;
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
