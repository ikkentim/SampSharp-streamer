### 0.12.0
- Updated for SampSharp 0.12.0. The libraries now target .NET 6 and .NET 10 instead of .NET Standard 2.1
- Added dynamic actors to SampSharp.Streamer.Entities (#22)
- Added wrappers for more native functions in SampSharp.Streamer.Entities, such as `SetRadiusMultiplier` and the update functions
- Fixed the `*Ex` functions for dynamic areas passing the priority in the wrong position (#23)
- Fixed the stream distance and draw distance of dynamic objects created with multiple worlds, interiors or players being swapped
- Fixed `ToggleAllForPlayer` of dynamic areas, checkpoints and race checkpoints
- Fixed `GetNoCameraCollision`, `RemoveMaterial` and `RemoveMaterialText` of dynamic objects throwing an exception
- Fixed the `StreamIn`, `StreamOut` and `PlayerGiveDamage` events of `DynamicActor` never being raised
- Fixed `GetPriority` always returning `Object` for every entry
- Fixed `GetPlayerVisibleDynamicCheckpoint` throwing an exception when no checkpoint is visible
- Fixed an exception when the points of an area which is not a polygon are requested
- Fixed queries for areas, points or array data throwing an exception when the result is empty
- Fixed dynamic map icons in SampSharp.Streamer.Entities being registered as race checkpoints
- Fixed `AttachCameraTo`, `NoCameraCol`, `SetNoCameraCol` and `IsAnyPlayerInAnyArea` in SampSharp.Streamer.Entities
- Fixed dynamic areas being destroyed immediately in SampSharp.Streamer.Entities (#25)
- Changed the `InvalidId` constants in SampSharp.Streamer.Entities to `0`, the invalid identifier of the streamer plugin

### 0.10.0-alpha1
- Added SampSharp.Streamer.Entities. Please note not every single streamer function is available yet in the API. Thanks @Eidorian for setting this up! (#20)
- Updated for streamer 2.9.5
- Updated for SampSharp 0.10.0-alpha1


### 0.9.0
- Updated for SampSharp 0.9.0

### 0.8.0
- Full release for SampSharp 0.8.0

### 0.8.0-alpha1
- Added more `IsDisposed` checks
- Updated for SampSharp 0.8-alpha6
- Updated for streamer 2.9.3

### 0.7.6264.17665
- Fixed DynamicObject.Edit not working

### 0.7.6119.34390-alpha
- Updated for SampSharp 0.7.6119.33589-alpha

### 0.7.6109.35966-alpha
- Added functionality that was missing for streamer 2.8.2

### 0.7.6108.26364-alpha
- Updated for streamer 2.8.2

### 0.7.6105.26449-alpha1
- Updated for SampSharp 0.7.6104.38929-alpha1

### 0.6.0
- Updated for SampSharp 0.6.0

### 0.5.0
- Updated for streamer plugin 2.7.7
- Fixed an issue with dynamic polygon areas.
- Removed unused `PlayerEditEventArgs.EditObjectResponse` parameter.
- Added `Streamer.PrintStackTraceOnError` (requires `Streamer.IsErrorCallbackEnabled` to be true).

### 0.4.0
- Updated for SampSharp 0.4.0

### 0.3.1
- Updated for SampSharp 0.3.1
- Updated for streamer plugin 2.7.5

### 0.2
- Initial version
