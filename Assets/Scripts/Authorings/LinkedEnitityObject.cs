using Unity.Entities;
using UnityEngine;

public class LinkedEntityObject : MonoBehaviour {


    class Baker : Baker<LinkedEntityObject> {
        public override void Bake(LinkedEntityObject authoring) {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponentObject(entity, new LinkedManobehObject { Value = authoring.gameObject });

        }
    }
}

public class LinkedManobehObject : IComponentData {
    public GameObject Value;
}
