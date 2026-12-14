using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class EntityAuthoring : MonoBehaviour {
    // Публичное свойство, чтобы другие скрипты могли узнать ID этой сущности
    public Entity LinkedEntity { get; private set; } = Entity.Null;

    private EntityManager _entityManager;

    void OnEnable() {
        var world = World.DefaultGameObjectInjectionWorld;
        if (world == null || !world.IsCreated) return;

        _entityManager = world.EntityManager;

        // 1. Создаём абсолютно пустую сущность (или сразу добавляем нужные компоненты)
        LinkedEntity = _entityManager.CreateEntity();
        _entityManager.AddComponent<LocalTransform>(LinkedEntity);
        // 2. Если нужно, чтобы сущность знала координаты этого GameObject:
        _entityManager.AddComponentObject(LinkedEntity, new LinkedManobehObject { Value = this.gameObject });
        _entityManager.AddComponentData(LinkedEntity, LocalTransform.FromPositionRotationScale(
            transform.position,
            transform.rotation,
            transform.localScale.x
        ));

        // 3. Можно добавить свои кастомные компоненты данных:
        // _entityManager.AddComponentData(LinkedEntity, new MyCustomData { Speed = 5f });
    }

    void Update() {
        //// Если позиция не нужна — метод Update() можно полностью удалить
        //if (LinkedEntity != Entity.Null && _entityManager.Exists(LinkedEntity)) {
        //    _entityManager.SetComponentData(LinkedEntity, LocalTransform.FromPositionRotationScale(
        //        transform.position,
        //        transform.rotation,
        //        transform.localScale.x
        //    ));
        //}
    }

    void OnDisable() {
        // Удаляем сущность из ECS-мира, когда GameObject выключается или уничтожается
        if (LinkedEntity != Entity.Null && _entityManager != null && _entityManager.Exists(LinkedEntity)) {
            _entityManager.DestroyEntity(LinkedEntity);
            LinkedEntity = Entity.Null;
        }
    }
}