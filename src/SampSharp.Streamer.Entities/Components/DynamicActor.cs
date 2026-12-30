// SampSharp.Streamer
// Copyright 2026 Tim Potze
// 
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System;
using SampSharp.Entities;
using SampSharp.Entities.SAMP;

namespace SampSharp.Streamer.Entities
{
    /// <summary>
    /// Represents a component which provides the data and functionality of a streamer dynamic actor.
    /// </summary>
    public sealed class DynamicActor : Component
    {
        private DynamicActor()
        {
        }

        /// <summary>
        /// Gets whether this dynamic actor is valid.
        /// </summary>
        public bool IsValid => GetComponent<NativeDynamicActor>().IsValidDynamicActor();

        /// <summary>
        /// Gets or sets the position of this dynamic actor.
        /// </summary>
        public Vector3 Position
        {
            get
            {
                GetComponent<NativeDynamicActor>().GetDynamicActorPos(out var x, out var y, out var z);
                return new Vector3(x, y, z);
            }
            set => GetComponent<NativeDynamicActor>().SetDynamicActorPos(value.X, value.Y, value.Z);
        }

        /// <summary>
        /// Gets or sets the facing angle of this dynamic actor.
        /// </summary>
        public float FacingAngle
        {
            get
            {
                GetComponent<NativeDynamicActor>().GetDynamicActorFacingAngle(out var angle);
                return angle;
            }
            set => GetComponent<NativeDynamicActor>().SetDynamicActorFacingAngle(value);
        }

        /// <summary>
        /// Gets or sets the health of this dynamic actor.
        /// </summary>
        public float Health
        {
            get
            {
                GetComponent<NativeDynamicActor>().GetDynamicActorHealth(out var health);
                return health;
            }
            set => GetComponent<NativeDynamicActor>().SetDynamicActorHealth(value);
        }

        /// <summary>
        /// Gets or sets whether this dynamic actor is invulnerable.
        /// </summary>
        public bool IsInvulnerable
        {
            get => GetComponent<NativeDynamicActor>().IsDynamicActorInvulnerable();
            set => GetComponent<NativeDynamicActor>().SetDynamicActorInvulnerable(value);
        }

        /// <summary>
        /// Gets or sets the virtual world of this dynamic actor.
        /// </summary>
        public int VirtualWorld
        {
            get => GetComponent<NativeDynamicActor>().GetDynamicActorVirtualWorld();
            set => GetComponent<NativeDynamicActor>().SetDynamicActorVirtualWorld(value);
        }

        /// <summary>
        /// Returns whether this dynamic actor is streamed in for the specified player.
        /// </summary>
        /// <param name="player">The player.</param>
        /// <returns><c>true</c> if streamed in; otherwise <c>false</c>.</returns>
        public bool IsStreamedIn(Player player)
        {
            if (player == null)
                throw new ArgumentNullException(nameof(player));

            return GetComponent<NativeDynamicActor>().IsDynamicActorStreamedIn(player.Entity.Handle);
        }

        /// <summary>
        /// Applies an animation to this dynamic actor.
        /// </summary>
        public void ApplyAnimation(string library, string name, float fDelta, bool loop, bool lockX, bool lockY,
            bool freeze, int time)
        {
            if (library == null)
                throw new ArgumentNullException(nameof(library));
            if (name == null)
                throw new ArgumentNullException(nameof(name));

            GetComponent<NativeDynamicActor>()
                .ApplyDynamicActorAnimation(library, name, fDelta, loop, lockX, lockY, freeze, time);
        }

        /// <summary>
        /// Gets the animation which was applied to this dynamic actor.
        /// </summary>
        public void GetAnimation(out string library, out string name, out float fDelta, out bool loop, out bool lockX,
            out bool lockY, out bool freeze, out int time)
        {
            GetComponent<NativeDynamicActor>().GetDynamicActorAnimation(out library, out name, out fDelta, out loop,
                out lockX, out lockY, out freeze, out time, 64, 64);
        }

        /// <summary>
        /// Clears the animations of this dynamic actor.
        /// </summary>
        public void ClearAnimations()
        {
            GetComponent<NativeDynamicActor>().ClearDynamicActorAnimations();
        }

        /// <summary>
        /// Toggles whether this dynamic actor is streamed for the specified player.
        /// </summary>
        /// <param name="player">The player.</param>
        /// <param name="toggle">Whether to stream the actor for the player.</param>
        /// <returns><c>true</c> on success; otherwise <c>false</c>.</returns>
        public bool ToggleForPlayer(Player player, bool toggle)
        {
            if (player == null)
                throw new ArgumentNullException(nameof(player));

            return GetComponent<NativeDynamicWorldObject>().ToggleItem(
                player.Entity.Handle, (int)StreamerType.Actor, Entity.Handle, toggle);
        }

        /// <inheritdoc />
        protected override void OnDestroyComponent()
        {
            GetComponent<NativeDynamicActor>().DestroyDynamicActor();
        }
    }
}
