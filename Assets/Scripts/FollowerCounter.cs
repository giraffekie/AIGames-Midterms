using UnityEngine;

public class FollowerCounter : MonoBehaviour
{
    private int followerCount = 0;
    
    public void AddFollower()
    {
        followerCount++;
        Debug.Log($"{gameObject.name} now has {followerCount} followers");
    }
    
    public void RemoveFollower()
    {
        followerCount--;
        Debug.Log($"{gameObject.name} now has {followerCount} followers");
    }
    
    public int GetFollowerCount()
    {
        return followerCount;
    }
}