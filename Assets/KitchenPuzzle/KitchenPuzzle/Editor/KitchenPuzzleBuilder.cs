using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
public class KitchenPuzzleBuilder : EditorWindow {
 GameObject honey,jam,plain,shelf,marker,reward;
 float spacing=.22f;
 [MenuItem("Tools/Build Kitchen Puzzle")]
 static void Open(){GetWindow<KitchenPuzzleBuilder>("Kitchen Puzzle");}
 void OnGUI(){
 EditorGUILayout.HelpBox("Place an empty GameObject at the CENTER of the left jar's base on the shelf. Rotate it so its local X points toward the right slot and local Z faces the player (adjust as needed).",MessageType.Info);
 honey=Field("Honey",honey); jam=Field("Jam",jam); plain=Field("Plain jar",plain); shelf=Field("Shelf",shelf); marker=Field("Left slot marker",marker); reward=Field("Optional reward",reward);
 spacing=EditorGUILayout.FloatField("Slot spacing (meters)",spacing);
 using(new EditorGUI.DisabledScope(!honey||!jam||!plain||!shelf||!marker||spacing<=0||honey==jam||honey==plain||jam==plain)) if(GUILayout.Button("Build Kitchen Puzzle")) Build();
 }
 GameObject Field(string label,GameObject obj){return (GameObject)EditorGUILayout.ObjectField(label,obj,typeof(GameObject),true);}
 Bounds BoundsOf(GameObject obj){var rs=obj.GetComponentsInChildren<Renderer>(); if(rs.Length==0)return new Bounds(obj.transform.position,Vector3.one*.1f); var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);return b;}
 T Add<T>(GameObject g) where T:Component {var c=g.GetComponent<T>();return c?c:Undo.AddComponent<T>(g);}
 void Build(){
 if(GameObject.Find("KitchenJarPuzzle")){EditorUtility.DisplayDialog("Already exists","Remove the existing KitchenJarPuzzle first if you want to rebuild.","OK");return;}
 Undo.IncrementCurrentGroup(); int group=Undo.GetCurrentGroup(); Undo.SetCurrentGroupName("Build kitchen puzzle");
 var root=new GameObject("KitchenJarPuzzle"); Undo.RegisterCreatedObjectUndo(root,"Create puzzle"); root.transform.SetPositionAndRotation(marker.transform.position,marker.transform.rotation);
 var puzzle=Undo.AddComponent<KitchenJarPuzzle>(root); puzzle.slots=new XRSocketInteractor[3];puzzle.correctOrder=new XRGrabInteractable[3];puzzle.reward=reward;
 GameObject[] jars={honey,jam,plain};
 for(int i=0;i<3;i++){
 var jar=jars[i]; var b=BoundsOf(jar); Undo.RecordObject(jar,"Configure jar");jar.isStatic=false;
 var box=Add<BoxCollider>(jar);Undo.RecordObject(box,"Fit collider");box.isTrigger=false;box.center=jar.transform.InverseTransformPoint(b.center);var s=jar.transform.lossyScale;box.size=new Vector3(b.size.x/Mathf.Max(.001f,Mathf.Abs(s.x)),b.size.y/Mathf.Max(.001f,Mathf.Abs(s.y)),b.size.z/Mathf.Max(.001f,Mathf.Abs(s.z)));
 var rb=Add<Rigidbody>(jar);Undo.RecordObject(rb,"Configure body");rb.useGravity=false;rb.isKinematic=true;
 var grab=Add<XRGrabInteractable>(jar);Undo.RecordObject(grab,"Configure grab");grab.colliders.Clear();grab.colliders.Add(box);grab.useDynamicAttach=false;grab.throwOnDetach=false;grab.movementType=XRBaseInteractable.MovementType.Kinematic;
 var attach=new GameObject("PuzzleJarBase");Undo.RegisterCreatedObjectUndo(attach,"Jar attach");attach.transform.SetParent(jar.transform,false);attach.transform.position=new Vector3(b.center.x,b.min.y,b.center.z);attach.transform.rotation=Quaternion.identity;grab.attachTransform=attach.transform;puzzle.correctOrder[i]=grab;
 var slot=new GameObject("JarSlot"+(i+1));Undo.RegisterCreatedObjectUndo(slot,"Create slot");slot.transform.SetParent(root.transform,false);slot.transform.localPosition=Vector3.right*spacing*i;
 var trigger=Undo.AddComponent<BoxCollider>(slot);trigger.isTrigger=true;trigger.center=Vector3.up*.08f;trigger.size=new Vector3(spacing*.7f,.19f,spacing*.7f);
 var socket=Undo.AddComponent<XRSocketInteractor>(slot);socket.attachTransform=slot.transform;socket.showInteractableHoverMeshes=false;puzzle.slots[i]=socket;
 }
 var sign=new GameObject("RecipeClue");Undo.RegisterCreatedObjectUndo(sign,"Create clue");sign.transform.SetParent(root.transform,false);sign.transform.localPosition=new Vector3(spacing, .28f, -.04f);sign.transform.localRotation=Quaternion.identity;var text=Undo.AddComponent<TextMesh>(sign);text.text="Honey, then jam,\nthen the plain jar.";text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.characterSize=.025f;text.fontSize=64;text.color=Color.white;puzzle.clue=text;
 Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(root.scene);Selection.activeGameObject=root;EditorUtility.DisplayDialog("Puzzle created","Check slot placement and clue orientation, then save and test. Jars have gravity disabled to avoid falling through decorative furniture.","OK");
 }
}
