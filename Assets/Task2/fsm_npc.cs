using UnityEngine;

public class fsm_npc : MonoBehaviour
{
    public enum NPCState {  Idle, Patrol, Chase, Search, Attack }
    public enum TargetStatus { None, Visible, Lost }

    [Header("States")]
    public NPCState currentState = NPCState.Patrol;
    public TargetStatus targetStatus = TargetStatus.None;
}
