using UnityEngine;

public partial class Destroyer : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Eğer çarpan şey düşmansa onu yok et
        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);
        }
    }
}