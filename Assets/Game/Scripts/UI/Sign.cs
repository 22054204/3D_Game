using UnityEngine;
using UnityEngine.UI;

namespace ProjectFreedom.UI
{
    // Line drawings in a 24-unit grid. Keep the parent button as the hit target.
    public sealed class Sign : MaskableGraphic
    {
        private string _symbol;
        public static void Add(Transform parent, string id, float x = 24)
        {
            var go = new GameObject("Icon", typeof(RectTransform));
            go.transform.SetParent(parent,false);
            var sign = go.AddComponent<Sign>();
            sign.raycastTarget = false;
            sign._symbol = id;
            sign.rectTransform.anchorMin = sign.rectTransform.anchorMax = new Vector2(0,.5f);
            sign.rectTransform.anchoredPosition = new Vector2(x,0);
            sign.rectTransform.sizeDelta = Vector2.one*26;
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            void Line(float x,float y,float u,float v)
            {
                var a = new Vector2(x-12,y-12);
                var b = new Vector2(u-12,v-12);
                var d = (b-a).normalized;
                var w = new Vector2(-d.y,d.x);
                int n = vh.currentVertCount;
                vh.AddVert(a+w-d*.45f,color,Vector2.zero);
                vh.AddVert(b+w+d*.45f,color,Vector2.zero);
                vh.AddVert(b-w+d*.45f,color,Vector2.zero);
                vh.AddVert(a-w-d*.45f,color,Vector2.zero);
                vh.AddTriangle(n,n+1,n+2);
                vh.AddTriangle(n,n+2,n+3);
            }
            void Path(params float[] p)
            {
                for(int i=2;i<p.Length;i+=2) Line(p[i-2],p[i-1],p[i],p[i+1]);
            }
            void Ring(float radius)
            {
                for(int i=0;i<16;i++)
                {
                    float a=i*Mathf.PI/8, b=(i+1)*Mathf.PI/8;
                    Line(12+radius*Mathf.Cos(a),12+radius*Mathf.Sin(a),12+radius*Mathf.Cos(b),12+radius*Mathf.Sin(b));
                }
            }
            switch(_symbol)
            {
                case "Music": Path(6,5,6,19,19,22,19,8,15,7,15,9,19,10); Path(6,6,2,5,2,3,6,4); break;
                case "Master": Path(2,9,2,15,6,15,12,20,12,4,6,9,2,9); Path(16,16,18,12,16,8); Path(19,20,22,12,19,4);break;
                case "BtnNewGame": Line(12,3,12,21); Line(3,12,21,12);break;
                case "BtnContinue": Path(6,3,6,21,21,12,6,3);break;
                case "BtnFreeRoam": Ring(10);Path(7,6,10,14,17,18,14,10,7,6);break;
                case "BtnRacing":Path(4,2,4,21,20,21,20,10,4,10);Line(4,15,20,15);Line(12,10,12,21);break;
                case "BtnStats":Line(5,3,5,11);Line(12,3,12,20);Line(19,3,19,15);break;
                case "BtnHelp":Ring(10);Line(12,6,12,13);Line(12,16,12,18);break;
                case "BtnGarage": case "Vehicle": Path(3,5,3,12,7,18,17,18,21,12,21,5,3,5);Line(3,12,21,12);Line(5,9,8,9);Line(16,9,19,9);break;
                case "BtnSettings":case "Effects":Line(3,7,21,7);Line(3,17,21,17);Line(8,4,8,10);Line(16,14,16,20);break;
                case "BtnChallenges":Path(4,20,20,20,18,12,12,8,6,12,4,20);Line(12,8,12,3);Line(7,3,17,3);break;
                case "BtnExit": Path(11,3,3,3,3,21,11,21);Line(9,12,22,12);Path(16,18,22,12,16,6);break;
                case "Environment": Path(1,4,10,20,19,4,1,4);Path(13,14,17,18,23,4,18,4);break;
                case "Jump": Path(3,12,12,21,21,12);Line(12,20,12,3);break;
                default: Ring(8);Line(12,1,12,8);Line(12,16,12,23);Line(1,12,8,12);Line(16,12,23,12);break;
            }
        }
    }
}
