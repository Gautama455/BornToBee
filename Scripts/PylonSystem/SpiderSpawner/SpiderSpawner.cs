using PlayerController.Anton;
using System.Linq;
using UnityEngine;

namespace PylonSystem.Anton
{
    public class SpiderSpawner : MonoBehaviour
    {
        [Header("Ссылка на префаб МР")]
        [SerializeField] private GameObject _spiderPrefab;

        [Header("Выбор точки спавна")]
        [SerializeField] private Transform _spawnPosition;

        [Header("Ссылка на коллайдер-триггер зоны спавна")]
        [SerializeField] private Collider _spawnCollider;

        private bool CanSpawn => !Physics.OverlapBox(_spawnCollider.bounds.center, _spawnCollider.bounds.extents,
            _spawnCollider.transform.rotation).Any(hit => hit.gameObject.GetComponent<SpiderRobot>() != null);

        public void TrySpawn()
        {
            if (CanSpawn)
                Instantiate(_spiderPrefab, _spawnPosition.position, Quaternion.identity);
            else Debug.Log($"Спавн невозможен, в зоне спавна есть другие объекты типа {_spiderPrefab.GetType()}");
        }
    }
}
