using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Unity.Entities;
using UnityEngine;

public class MyEntityAuthoring : MonoBehaviour {
    public GameObject Rhino;

    class Baker : Baker<MyEntityAuthoring> {
        public override void Bake(MyEntityAuthoring authoring) {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Prefabs {
                Rhino = GetEntity(authoring.Rhino, TransformUsageFlags.Dynamic)
            });
        }
    }
}

public struct Prefabs : IComponentData {
    public Entity Rhino;
}