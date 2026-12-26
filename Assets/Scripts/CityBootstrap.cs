using UnityEngine;

public class CityBootstrap : MonoBehaviour
{
    void Start()
    {
        CreateGround();
        CreateBuilding("Family House", new Vector3(0, 1.5f, 8), new Vector3(8, 3, 7), new Color(.75f,.62f,.45f));
        CreateBuilding("Dainik Jagran Printing Press", new Vector3(16, 2, 5), new Vector3(12, 4, 10), new Color(.55f,.6f,.68f));
        CreateBuilding("Shop", new Vector3(-12, 1.5f, 5), new Vector3(7, 3, 7), new Color(.7f,.72f,.55f));
        CreatePlayer();
        CreateNPC("Anshul", new Vector3(3, 1, 4), Color.cyan);
        CreateNPC("Bhavna", new Vector3(-3, 1, 4), Color.magenta);
        CreateNPC("Rudra", new Vector3(5, 1, 10), Color.green);
        CreateLight();
    }

    void CreateGround()
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "City Ground";
        ground.transform.localScale = new Vector3(12,1,12);
        ground.GetComponent<Renderer>().material.color = new Color(.28f,.38f,.28f);
    }

    void CreateBuilding(string title, Vector3 pos, Vector3 scale, Color color)
    {
        var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.name = title; b.transform.position = pos; b.transform.localScale = scale;
        b.GetComponent<Renderer>().material.color = color;
    }

    void CreatePlayer()
    {
        var p = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        p.name = "Player";
        p.transform.position = new Vector3(0,1,0);
        p.AddComponent<CharacterController>();
        p.AddComponent<MobilePlayerController>();
        var cam = new GameObject("Player Camera").AddComponent<Camera>();
        cam.transform.SetParent(p.transform);
        cam.transform.localPosition = new Vector3(0, .65f, 0);
        cam.transform.localRotation = Quaternion.identity;
        cam.tag = "MainCamera";
    }

    void CreateNPC(string npcName, Vector3 pos, Color color)
    {
        var n = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        n.name = npcName; n.transform.position = pos;
        n.GetComponent<Renderer>().material.color = color;
        n.AddComponent<NPCInteract>();
    }

    void CreateLight()
    {
        var lightObj = new GameObject("Sun");
        var light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightObj.transform.rotation = Quaternion.Euler(50,-30,0);
    }
}
