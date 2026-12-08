using BunkerEscape.Gameplay.Interactables;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace BunkerEscape.Editor
{
    public static class MezzanineRecorderBuilder
    {
        private static Material Finish(string name) =>
            AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_" + name + ".mat");

        public static TapeRecorderInteractable PlaceOn(GameObject desk)
        {
            var existing = desk.GetComponentInChildren<TapeRecorderInteractable>(true);
            if (existing != null) return existing;
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/WaterRising.mp3");
            if (clip == null) throw new System.InvalidOperationException("Missing Coast Radio tape clip.");

            // Build in world units first so imported FBX scale never stretches the machine.
            var top = desk.GetComponentInChildren<MeshRenderer>().bounds;
            var recorder = new GameObject("Coast Radio cassette recorder");
            var root = recorder.transform;
            root.position = new Vector3(top.center.x, top.max.y + 0.003f, top.center.z);
            root.rotation = Quaternion.Euler(0f, 70f, 0f);
            root.SetParent(desk.transform, true);

            var rubber = Finish("RubberBlack");
            var body = Finish("SteelOlive");
            var trim = Finish("SteelDark");
            var spool = Finish("BandageCloth");
            var highlight = Finish("MeterBarYellow");
            Part(root, "Rubber foot", new Vector3(0,.016f,0), new Vector3(.54f,.032f,.33f), rubber);
            Part(root, "Metal shell", new Vector3(0,.072f,0), new Vector3(.64f,.094f,.38f), body);
            Part(root, "Faceplate", new Vector3(0,.123f,0), new Vector3(.61f,.012f,.35f), trim);
            Part(root, "Cassette bay", new Vector3(-.09f,.134f,.02f), new Vector3(.33f,.016f,.19f), rubber);
            Part(root, "Tape label", new Vector3(-.09f,.144f,.077f), new Vector3(.29f,.007f,.053f), spool);
            var hubs = new Transform[2];
            for (int i=0; i<hubs.Length; i++)
            {
                var hub = Part(root, "Tape reel", new Vector3(-.166f+i*.15f,.144f,-.008f),
                    new Vector3(.071f,.011f,.071f), spool, PrimitiveType.Cylinder);
                // Childless rotating marker parent with unit scale avoids skew in the stripe.
                var axle = new GameObject("Spindle mark").transform;
                axle.SetParent(root,false);
                axle.localPosition = hub.localPosition + Vector3.up*.012f;
                Part(axle, "Drive slot", Vector3.zero, new Vector3(.039f,.004f,.012f), rubber);
                hubs[i]=axle;
            }
            for (int i=0; i<7; i++)
                Part(root,"Speaker grille",new Vector3(.171f,.133f,-.07f+i*.026f),new Vector3(.162f,.007f,.009f),rubber);
            for (int i=0; i<4; i++)
                Part(root,i==0?"Play key":"Transport key",new Vector3(-.214f+i*.079f,.143f,-.134f),
                    new Vector3(.064f,.034f,.054f),i==0?highlight:rubber);
            Part(root,"Pilot lamp bezel",new Vector3(.218f,.136f,-.134f),new Vector3(.029f,.017f,.029f),rubber,PrimitiveType.Cylinder);
            var lamp=Part(root,"Playback lamp",new Vector3(.218f,.148f,-.134f),new Vector3(.021f,.01f,.021f),Finish("RedLED"),PrimitiveType.Cylinder);
            for(int i=0;i<2;i++)
                Part(root,"Carry handle mount",new Vector3((i==0?-1:1)*.21f,.083f,.213f),new Vector3(.027f,.029f,.08f),trim);
            Part(root,"Carry grip",new Vector3(0,.083f,.25f),new Vector3(.445f,.034f,.035f),rubber);
            var label = new GameObject("Cassette lettering", typeof(RectTransform)).AddComponent<TextMeshPro>();
            label.transform.SetParent(root,false);
            label.transform.localPosition = new Vector3(-.09f,.150f,.076f);
            label.transform.localRotation = Quaternion.Euler(90f,0f,0f);
            label.rectTransform.sizeDelta = new Vector2(.28f,.045f);
            label.fontSize=.23f;
            label.alignment=TextAlignmentOptions.Center;
            label.color=new Color(.07f,.08f,.07f);
            label.text="COAST RADIO";
            var hit=recorder.AddComponent<BoxCollider>();
            hit.center=new Vector3(0,.085f,.025f);
            hit.size=new Vector3(.66f,.17f,.44f);
            var speaker=recorder.AddComponent<AudioSource>();
            speaker.playOnAwake=false;
            speaker.loop=false;
            speaker.clip=clip;
            speaker.spatialBlend=.25f;
            speaker.minDistance=2.5f;
            speaker.dopplerLevel=0f;
            speaker.priority=32;
            var interaction=recorder.AddComponent<TapeRecorderInteractable>();
            interaction.Configure(speaker,lamp.gameObject,hubs);
            return interaction;
        }

        private static Transform Part(Transform parent,string name,Vector3 position,Vector3 scale,
            Material material, PrimitiveType shape=PrimitiveType.Cube)
        {
            var part=GameObject.CreatePrimitive(shape);
            part.name=name;
            part.transform.SetParent(parent,false);
            part.transform.localPosition=position;
            part.transform.localScale=scale;
            part.GetComponent<Renderer>().sharedMaterial=material;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            return part.transform;
        }
    }
}

