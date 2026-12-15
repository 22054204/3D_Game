using System.Collections.Generic;
using UnityEngine;

namespace ProjectFreedom.World
{
    // One vertex-coloured mesh per rigid part or scenery cluster. Distances are in metres.
    internal sealed class Forms
    {
        private static Material _surface;
        private readonly List<Vector3> _v = new List<Vector3>();
        private readonly List<Color32> _c = new List<Color32>();
        private readonly List<int> _tri = new List<int>();
        public static Color32 Ink(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        public const int Paint = -1, Glass = -2, Tyre = 0x202431, Steel = 0xcbd5dc;
        public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int rgb)
        {
            int n=_v.Count;
            _v.Add(a);_v.Add(b);_v.Add(c);_v.Add(d);
            var tone=Ink(rgb);
            tone.a = rgb==Paint ? (byte)0 : rgb==Glass ? (byte)128 : rgb==0xffcd7d ? (byte)192 : (byte)255;
            for(int i=0;i<4;i++) _c.Add(tone);
            _tri.Add(n); _tri.Add(n+1); _tri.Add(n+2);
            _tri.Add(n); _tri.Add(n+2); _tri.Add(n+3);
        }
        public void Box(float x,float y,float z,float w,float h,float l,int color)
        {
            var p=new Vector3(x,y,z);
            var u=Vector3.right*w*.5f;var v=Vector3.up*h*.5f;var f=Vector3.forward*l*.5f;
            for(int s=-1;s<=1;s+=2)
            {
                Face(p+s*f,s*u,v,color);
                Face(p+s*u,-s*f,v,color);
                Face(p+s*v,u,-s*f,color);
            }
        }
        public void Face(Vector3 center,Vector3 u,Vector3 v,int rgb)
            => Quad(center-u-v,center+u-v,center+u+v,center-u+v,rgb);

        public void Tube(Vector3 a, Vector3 b,float r,float end,int rgb,int sides=9,float squash=1)
        {
            var axis=(b-a).normalized;
            var across=Vector3.Cross(axis,Mathf.Abs(axis.y)>.92f?Vector3.forward:Vector3.up).normalized;
            var depth=Vector3.Cross(axis,across)*squash;
            Vector3 prev=across;
            for(int i=1;i<=sides;i++)
            {
                float t=i*2*Mathf.PI/sides;
                Vector3 next=across*Mathf.Cos(t)+depth*Mathf.Sin(t);
                Quad(a+r*prev,a+r*next,b+end*next,b+end*prev,rgb);
                Quad(a,a+r*next,a+r*prev,a,rgb);
                Quad(b,b+end*prev,b+end*next,b,rgb);
                prev=next;
            }
        }
        public void Oval(float x,float y,float z,float w,float h,float d,int rgb,int sides=10)
        {
            Vector3 Unit(float i,float j)
            {
                float lat=(j/6f-.5f)*Mathf.PI;
                float angle=i*2*Mathf.PI/sides;
                return new Vector3(x+w*Mathf.Cos(lat)*Mathf.Cos(angle),y+h*Mathf.Sin(lat),z+d*Mathf.Cos(lat)*Mathf.Sin(angle));
            }
            for(int j=0;j<6;j++)
                for(int i=0;i<sides;i++) Quad(Unit(i,j),Unit(i,j+1),Unit(i+1,j+1),Unit(i+1,j),rgb);
        }
        public Transform Bake(Transform parent,string name,Vector3 pos=default)
        {
            var part=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer),typeof(PartMesh));
            part.transform.SetParent(parent,false);
            part.transform.localPosition=pos;
            var mesh=new Mesh {name=name};
            if(_v.Count>65534) mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(_v);
            mesh.SetTriangles(_tri,0);
            mesh.SetColors(_c);
            mesh.RecalculateNormals();
            mesh.UploadMeshData(true);
            part.GetComponent<MeshFilter>().sharedMesh=mesh;
            if(!_surface) _surface=new Material(Resources.Load<Shader>("HorizonSurface")) {enableInstancing=true};
            part.GetComponent<MeshRenderer>().sharedMaterial=_surface;
            _v.Clear();_tri.Clear();_c.Clear();
            return part.transform;
        }
        internal static void Finish(Renderer r,Color color)
        {
            var block=new MaterialPropertyBlock();
            block.SetColor("_Paint",color);
            r.SetPropertyBlock(block);
        }
    }
}
