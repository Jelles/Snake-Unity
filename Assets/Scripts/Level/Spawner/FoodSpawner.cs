using System.Collections;
using Level.Controllers;
using UnityEngine;

namespace Level.Spawner
{
    public class FoodSpawner : Spawner
    {
        [SerializeField] private GameObject prefab;
        private GameObject _currentFood;
        void Start()
        {
            LevelController = transform.parent.GetComponent<LevelController>();
            LevelController.GetLevelSize(out var w, out var h);
            Width = w;
            Height = h;
            
            Spawn();
        }

        public override void Spawn()
        {
            _currentFood = Instantiate(prefab, transform);
            _currentFood.transform.position = GetRandomLocation();
            
            StartCoroutine(SpawnNewCoroutine());
        }
        
        private IEnumerator SpawnNewCoroutine()
        {
            if (_currentFood != null)
            {
                yield return new WaitForSeconds(10);
                Destroy(_currentFood);
                Spawn();
            }
        }
    }
}
