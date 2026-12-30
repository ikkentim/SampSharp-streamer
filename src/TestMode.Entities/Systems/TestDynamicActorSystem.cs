using SampSharp.Entities;
using SampSharp.Entities.SAMP;
using SampSharp.Entities.SAMP.Commands;
using SampSharp.Streamer.Entities;

namespace TestMode.Entities.Systems
{
    /// <summary>
    /// System to test Dynamic Actor.
    /// </summary>
    public class TestDynamicActorSystem : ISystem
    {
        [PlayerCommand]
        public void CreateActorCommand(Player player, int modelId, IStreamerService streamerService)
        {
            var actor = streamerService.CreateDynamicActor(modelId, player.Position, 0, invulnerable: false,
                virtualWorld: player.VirtualWorld);

            player.SendClientMessage($"DynamicActor {actor.Entity.Handle} created.");
        }

        [PlayerCommand]
        public void DestroyActorCommand(Player player, int actorId, IEntityManager entityManager)
        {
            entityManager.Destroy(StreamerEntities.GetDynamicActorId(actorId));

            player.SendClientMessage($"DynamicActor {actorId} destroyed.");
        }

        [Event]
        public void OnDynamicActorStreamIn(DynamicActor actor, Player player)
        {
            player.SendClientMessage($"DynamicActor {actor.Entity.Handle} streamed in.");
        }

        [Event]
        public void OnDynamicActorStreamOut(DynamicActor actor, Player player)
        {
            player.SendClientMessage($"DynamicActor {actor.Entity.Handle} streamed out.");
        }

        [Event]
        public void OnPlayerGiveDamageDynamicActor(Player player, DynamicActor actor, float amount, Weapon weapon, BodyPart bodyPart)
        {
            player.SendClientMessage($"Hit DynamicActor {actor.Entity.Handle} with {weapon} for {amount} ({bodyPart}).");
        }
    }
}
