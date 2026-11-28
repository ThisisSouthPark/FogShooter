// 위치: Assets/Editor/BuildingBuilder50.cs
// 메뉴: Tools > Building > Create 2F Building (50 Primitives)
// 씬 YAML은 건드리지 않고, 에디터 API(CreatePrimitive, Undo)로만 오브젝트를 생성합니다.
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BuildingBuilder50
{
    const string RootName = "House_50";
    const string MatFolder = "Assets/BuildingMaterials";
    const int TargetCount = 50;

    static int count;
    static readonly Dictionary<string, Material> matCache = new Dictionary<string, Material>();

    [MenuItem("Tools/Building/Create 2F Building (50 Primitives)")]
    static void Create()
    {
        var old = GameObject.Find(RootName);
        if (old != null)
        {
            if (!EditorUtility.DisplayDialog("건물 재생성", $"기존 '{RootName}'을(를) 삭제하고 다시 만들까요?", "재생성", "취소"))
                return;
            Undo.DestroyObjectImmediate(old);
        }

        count = 0;
        matCache.Clear();
        EnsureFolder();

        // 재질
        var concrete = Mat("Concrete", new Color(0.55f, 0.55f, 0.57f));
        var wall = Mat("Wall", new Color(0.92f, 0.88f, 0.78f));
        var trim = Mat("Trim", new Color(0.30f, 0.22f, 0.16f));
        var glass = Mat("Glass", new Color(0.55f, 0.75f, 0.90f));
        var door = Mat("Door", new Color(0.40f, 0.22f, 0.10f));
        var metal = Mat("Metal", new Color(0.15f, 0.15f, 0.17f));
        var roofMat = Mat("Roof", new Color(0.45f, 0.18f, 0.15f));
        var brass = Mat("Brass", new Color(0.80f, 0.65f, 0.25f));

        // 그룹(빈 오브젝트 - 도형 수에 포함하지 않음)
        var root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Create Building");
        Transform gBase = Group(root, "00_Base");
        Transform gFloor1 = Group(root, "01_Floor1");
        Transform gSlab = Group(root, "02_Slabs");
        Transform gFloor2 = Group(root, "03_Floor2");
        Transform gBalcony = Group(root, "04_Balcony");
        Transform gRoof = Group(root, "05_Roof");

        // ── 기초 (1) ─────────────────────────────
        P(PrimitiveType.Cube, "Foundation", gBase, new Vector3(0, 0.1f, 0), new Vector3(9, 0.2f, 7), concrete);

        // ── 1층 벽 (6) ───────────────────────────
        P(PrimitiveType.Cube, "F1_Wall_Back", gFloor1, new Vector3(0, 1.7f, 2.85f), new Vector3(8, 3, 0.3f), wall);
        P(PrimitiveType.Cube, "F1_Wall_Left", gFloor1, new Vector3(-3.85f, 1.7f, 0), new Vector3(0.3f, 3, 5.4f), wall);
        P(PrimitiveType.Cube, "F1_Wall_Right", gFloor1, new Vector3(3.85f, 1.7f, 0), new Vector3(0.3f, 3, 5.4f), wall);
        P(PrimitiveType.Cube, "F1_Wall_FrontLeft", gFloor1, new Vector3(-2.35f, 1.7f, -2.85f), new Vector3(3.3f, 3, 0.3f), wall);
        P(PrimitiveType.Cube, "F1_Wall_FrontRight", gFloor1, new Vector3(2.35f, 1.7f, -2.85f), new Vector3(3.3f, 3, 0.3f), wall);
        P(PrimitiveType.Cube, "F1_Lintel", gFloor1, new Vector3(0, 2.8f, -2.85f), new Vector3(1.4f, 0.8f, 0.3f), wall);

        // 현관문 + 손잡이 (2)
        P(PrimitiveType.Cube, "F1_Door", gFloor1, new Vector3(0, 1.3f, -2.85f), new Vector3(1.2f, 2.1f, 0.1f), door);
        P(PrimitiveType.Sphere, "F1_DoorHandle", gFloor1, new Vector3(0.45f, 1.3f, -2.95f), Vector3.one * 0.12f, brass);

        // 1층 창문 4개 x (유리 + 창턱) = 8
        foreach (int s in new[] { -1, 1 })
        {
            P(PrimitiveType.Cube, "F1_Window_Front_Glass", gFloor1, new Vector3(s * 2.35f, 1.8f, -3.02f), new Vector3(1.2f, 1.2f, 0.06f), glass);
            P(PrimitiveType.Cube, "F1_Window_Front_Sill", gFloor1, new Vector3(s * 2.35f, 1.1f, -3.08f), new Vector3(1.5f, 0.1f, 0.25f), trim);
            P(PrimitiveType.Cube, "F1_Window_Side_Glass", gFloor1, new Vector3(s * 4.02f, 1.8f, 0), new Vector3(0.06f, 1.2f, 1.2f), glass);
            P(PrimitiveType.Cube, "F1_Window_Side_Sill", gFloor1, new Vector3(s * 4.08f, 1.1f, 0), new Vector3(0.25f, 0.1f, 1.5f), trim);
        }

        // 현관 계단 (1)
        P(PrimitiveType.Cube, "Entrance_Step", gBase, new Vector3(0, 0.275f, -3.4f), new Vector3(1.8f, 0.15f, 0.8f), concrete);

        // ── 슬래브 (2): 2층 바닥 + 발코니 바닥 ──────
        P(PrimitiveType.Cube, "Slab_Floor2", gSlab, new Vector3(0, 3.35f, 0), new Vector3(8.4f, 0.3f, 6.4f), concrete);
        P(PrimitiveType.Cube, "Slab_Balcony", gSlab, new Vector3(0, 3.35f, -4.0f), new Vector3(5, 0.3f, 2), concrete);

        // 발코니 하부 기둥 (2)
        foreach (int s in new[] { -1, 1 })
            P(PrimitiveType.Cylinder, "Balcony_Column", gBalcony, new Vector3(s * 2.3f, 1.7f, -4.75f), new Vector3(0.3f, 1.5f, 0.3f), concrete);

        // ── 2층 벽 (4) ───────────────────────────
        P(PrimitiveType.Cube, "F2_Wall_Back", gFloor2, new Vector3(0, 5.0f, 2.85f), new Vector3(8, 3, 0.3f), wall);
        P(PrimitiveType.Cube, "F2_Wall_Left", gFloor2, new Vector3(-3.85f, 5.0f, 0), new Vector3(0.3f, 3, 5.4f), wall);
        P(PrimitiveType.Cube, "F2_Wall_Right", gFloor2, new Vector3(3.85f, 5.0f, 0), new Vector3(0.3f, 3, 5.4f), wall);
        P(PrimitiveType.Cube, "F2_Wall_Front", gFloor2, new Vector3(0, 5.0f, -2.85f), new Vector3(8, 3, 0.3f), wall);

        // 2층 창문 4개 x 2 = 8 (정면 2 + 측면 2)
        foreach (int s in new[] { -1, 1 })
        {
            P(PrimitiveType.Cube, "F2_Window_Front_Glass", gFloor2, new Vector3(s * 2.6f, 5.1f, -3.02f), new Vector3(1.2f, 1.2f, 0.06f), glass);
            P(PrimitiveType.Cube, "F2_Window_Front_Sill", gFloor2, new Vector3(s * 2.6f, 4.45f, -3.08f), new Vector3(1.5f, 0.1f, 0.25f), trim);
            P(PrimitiveType.Cube, "F2_Window_Side_Glass", gFloor2, new Vector3(s * 4.02f, 5.1f, 0), new Vector3(0.06f, 1.2f, 1.2f), glass);
            P(PrimitiveType.Cube, "F2_Window_Side_Sill", gFloor2, new Vector3(s * 4.08f, 4.45f, 0), new Vector3(0.25f, 0.1f, 1.5f), trim);
        }

        // 발코니 출입문(유리문) (1)
        P(PrimitiveType.Cube, "F2_BalconyDoor", gFloor2, new Vector3(0, 4.65f, -3.02f), new Vector3(1.4f, 2.2f, 0.06f), glass);

        // ── 발코니 난간: 기둥 6 + 손잡이 레일 3 = 9 ──
        foreach (float x in new[] { -2.4f, -0.8f, 0.8f, 2.4f })
            P(PrimitiveType.Cylinder, "Rail_Post_Front", gBalcony, new Vector3(x, 4.0f, -4.9f), new Vector3(0.1f, 0.5f, 0.1f), metal);
        foreach (int s in new[] { -1, 1 })
            P(PrimitiveType.Cylinder, "Rail_Post_Side", gBalcony, new Vector3(s * 2.4f, 4.0f, -3.1f), new Vector3(0.1f, 0.5f, 0.1f), metal);

        P(PrimitiveType.Cube, "Rail_Top_Front", gBalcony, new Vector3(0, 4.55f, -4.9f), new Vector3(4.9f, 0.1f, 0.1f), metal);
        P(PrimitiveType.Cube, "Rail_Top_Left", gBalcony, new Vector3(-2.4f, 4.55f, -4.0f), new Vector3(0.1f, 0.1f, 1.9f), metal);
        P(PrimitiveType.Cube, "Rail_Top_Right", gBalcony, new Vector3(2.4f, 4.55f, -4.0f), new Vector3(0.1f, 0.1f, 1.9f), metal);

        // ── 지붕: 슬래브 1 + 난간벽 4 + 굴뚝 1 = 6 ───
        P(PrimitiveType.Cube, "Roof_Slab", gRoof, new Vector3(0, 6.6f, 0), new Vector3(8.4f, 0.2f, 6.4f), roofMat);
        P(PrimitiveType.Cube, "Roof_Parapet_F", gRoof, new Vector3(0, 6.95f, -3.1f), new Vector3(8.4f, 0.5f, 0.2f), roofMat);
        P(PrimitiveType.Cube, "Roof_Parapet_B", gRoof, new Vector3(0, 6.95f, 3.1f), new Vector3(8.4f, 0.5f, 0.2f), roofMat);
        P(PrimitiveType.Cube, "Roof_Parapet_L", gRoof, new Vector3(-4.1f, 6.95f, 0), new Vector3(0.2f, 0.5f, 6.0f), roofMat);
        P(PrimitiveType.Cube, "Roof_Parapet_R", gRoof, new Vector3(4.1f, 6.95f, 0), new Vector3(0.2f, 0.5f, 6.0f), roofMat);
        P(PrimitiveType.Cube, "Roof_Chimney", gRoof, new Vector3(2.5f, 7.4f, 1.5f), new Vector3(0.8f, 1.4f, 0.8f), concrete);

        AssetDatabase.SaveAssets();

        if (count != TargetCount)
            Debug.LogError($"[BuildingBuilder50] 도형 수가 {count}개입니다 (목표 {TargetCount}).");
        else
            Debug.Log($"[BuildingBuilder50] 도형 {count}개로 건물 생성 완료.");

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = root;
        if (SceneView.lastActiveSceneView != null)
            SceneView.lastActiveSceneView.FrameSelected();
    }

    // ── helpers ────────────────────────────────
    static Transform Group(GameObject root, string name)
    {
        var g = new GameObject(name);
        g.transform.SetParent(root.transform, false);
        return g.transform;
    }

    static GameObject P(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(type);
        Undo.RegisterCreatedObjectUndo(go, "Create Primitive");
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        count++;
        return go;
    }

    static Material Mat(string name, Color color)
    {
        if (matCache.TryGetValue(name, out var cached)) return cached;

        string path = $"{MatFolder}/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader) { color = color };
            AssetDatabase.CreateAsset(mat, path);
        }
        matCache[name] = mat;
        return mat;
    }

    static void EnsureFolder()
    {
        if (!AssetDatabase.IsValidFolder(MatFolder))
            AssetDatabase.CreateFolder("Assets", "BuildingMaterials");
    }
}