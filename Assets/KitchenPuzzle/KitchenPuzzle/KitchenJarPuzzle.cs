using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
public class KitchenJarPuzzle : MonoBehaviour {
 public XRSocketInteractor[] slots;
 public XRGrabInteractable[] correctOrder;
 public GameObject reward;
 public TextMesh clue;
 public UnityEvent onSolved = new UnityEvent();
 private bool solved;
 void Start(){ if(reward) reward.SetActive(false); }
 void Update(){
 if(solved || slots == null || correctOrder == null || slots.Length != 3 || correctOrder.Length != 3) return;
 bool full=true, correct=true;
 for(int i=0;i<3;i++){
 if(!slots[i] || !correctOrder[i]) return;
 var selected=slots[i].interactablesSelected;
 if(selected.Count==0){full=false; correct=false;} else if(selected[0].transform != correctOrder[i].transform) correct=false;
 }
 if(clue) clue.text=full && !correct ? "Wrong order. Try again." : "Honey, then jam,\nthen the plain jar.";
 if(!correct) return;
 solved=true; if(clue) clue.text="Recipe complete!"; if(reward) reward.SetActive(true); onSolved.Invoke(); Debug.Log("Kitchen puzzle solved!");
 }
}
