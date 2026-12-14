using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
public partial struct SpawnSystem : ISystem {
    int Xrow;
    int Zrow;
    public void OnCreate(ref SystemState state) {
        state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        state.RequireForUpdate<Prefabs>();
        Xrow = 20;
        Zrow = 50;
    }

    public void OnUpdate(ref SystemState state) {
        state.Enabled = false;
        var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
        var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var spawner in SystemAPI.Query<Prefabs>()) {
            for (int x = 0; x < Xrow; x++)
                for (int z = 0; z < Zrow; z++) {
                    var entity = ecb.Instantiate(spawner.Rhino);
                    ecb.AddComponent<MinionTag>(entity);
                    ecb.SetComponent(entity, LocalTransform.FromPosition(x*4, 0, z*3));
                }
        }
       
    }
}
