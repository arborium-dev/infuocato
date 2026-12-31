using UnityEngine;
using UnityEngine.UI;
public class TheBigButton : MonoBehaviour
{ 
   public Button theBigPlay;
   
   public void TheBigPlay()
   {
       Debug.Log("ARKHE");
       theBigPlay.interactable = false;
       
   }

}
