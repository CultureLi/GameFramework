using System.Collections.Generic;
public class AOTGenericReferences : UnityEngine.MonoBehaviour
{

	// {{ AOT assemblies
	public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
	{
		"Google.Protobuf.dll",
		"Newtonsoft.Json.dll",
		"System.Core.dll",
		"System.dll",
		"UniTask.dll",
		"Unity.Addressables.dll",
		"Unity.Collections.dll",
		"Unity.ResourceManager.dll",
		"UnityEngine.AndroidJNIModule.dll",
		"UnityEngine.CoreModule.dll",
		"UnityEngine.JSONSerializeModule.dll",
		"com.bartofzo.nativetrees.dll",
		"mscorlib.dll",
	};
	// }}

	// {{ constraint implement type
	// }} 

	// {{ AOT generic types
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<GameEntry.LoginSession.<LoginAsync>d__22>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<GameEntry.LoginSession.<LoginAsync>d__22>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid.<>c<GameEntry.GameEntryMgr.<Entry>d__0>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid.<>c<GameEntry.UIGameEntryLogin.<LoginAsync>d__11>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid.<>c<GameMain.GameMainEntryMgr.<Entry>d__0>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<GameEntry.GameEntryMgr.<Entry>d__0>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<GameEntry.UIGameEntryLogin.<LoginAsync>d__11>
	// Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<GameMain.GameMainEntryMgr.<Entry>d__0>
	// Cysharp.Threading.Tasks.ITaskPoolNode<object>
	// Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit>
	// DelegateList<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>>
	// DelegateList<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
	// DelegateList<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// DelegateList<float>
	// Google.Protobuf.Collections.RepeatedField.<GetEnumerator>d__29<object>
	// Google.Protobuf.Collections.RepeatedField<object>
	// Google.Protobuf.FieldCodec.<>c<object>
	// Google.Protobuf.FieldCodec.<>c__DisplayClass38_0<object>
	// Google.Protobuf.FieldCodec.<>c__DisplayClass39_0<object>
	// Google.Protobuf.FieldCodec.InputMerger<object>
	// Google.Protobuf.FieldCodec.ValuesMerger<object>
	// Google.Protobuf.FieldCodec<object>
	// Google.Protobuf.IDeepCloneable<object>
	// Google.Protobuf.IMessage<object>
	// Google.Protobuf.MessageParser.<>c__DisplayClass2_0<object>
	// Google.Protobuf.MessageParser<object>
	// Google.Protobuf.ValueReader<object>
	// Google.Protobuf.ValueWriter<object>
	// NativeTrees.IQuadtreeRangeVisitor<int>
	// NativeTrees.NativeQuadtree.ExtentsBounds<int>
	// NativeTrees.NativeQuadtree.ObjWrapper<int>
	// NativeTrees.NativeQuadtree.QuarterSizeBounds<int>
	// NativeTrees.NativeQuadtree<int>
	// System.Action<DotRecast.Core.Numerics.RcVec3f>
	// System.Action<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Action<GameMain.WorldCameraController.PositionTrace>
	// System.Action<System.ValueTuple<int,int,int,byte,int>>
	// System.Action<System.ValueTuple<int,int>>
	// System.Action<TMPro.VertexGradient>
	// System.Action<UnityEngine.Color>
	// System.Action<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,object>
	// System.Action<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>>
	// System.Action<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
	// System.Action<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Action<UnityEngine.Vector2>
	// System.Action<UnityEngine.Vector3>
	// System.Action<byte,object>
	// System.Action<byte>
	// System.Action<float>
	// System.Action<int,byte>
	// System.Action<int,object>
	// System.Action<int>
	// System.Action<object,object>
	// System.Action<object>
	// System.Action<uint,object>
	// System.Action<ulong>
	// System.ArraySegment.Enumerator<DotRecast.Detour.DtStraightPath>
	// System.ArraySegment.Enumerator<NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// System.ArraySegment.Enumerator<UnityEngine.jvalue>
	// System.ArraySegment.Enumerator<byte>
	// System.ArraySegment.Enumerator<int>
	// System.ArraySegment.Enumerator<long>
	// System.ArraySegment.Enumerator<object>
	// System.ArraySegment.Enumerator<uint>
	// System.ArraySegment<DotRecast.Detour.DtStraightPath>
	// System.ArraySegment<NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// System.ArraySegment<UnityEngine.jvalue>
	// System.ArraySegment<byte>
	// System.ArraySegment<int>
	// System.ArraySegment<long>
	// System.ArraySegment<object>
	// System.ArraySegment<uint>
	// System.ByReference<DotRecast.Detour.DtStraightPath>
	// System.ByReference<NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// System.ByReference<UnityEngine.jvalue>
	// System.ByReference<byte>
	// System.ByReference<int>
	// System.ByReference<long>
	// System.ByReference<object>
	// System.ByReference<uint>
	// System.Collections.Concurrent.ConcurrentQueue.<Enumerate>d__28<object>
	// System.Collections.Concurrent.ConcurrentQueue.Segment<object>
	// System.Collections.Concurrent.ConcurrentQueue<object>
	// System.Collections.Generic.ArraySortHelper<DotRecast.Core.Numerics.RcVec3f>
	// System.Collections.Generic.ArraySortHelper<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.ArraySortHelper<GameMain.WorldCameraController.PositionTrace>
	// System.Collections.Generic.ArraySortHelper<System.ValueTuple<int,int,int,byte,int>>
	// System.Collections.Generic.ArraySortHelper<System.ValueTuple<int,int>>
	// System.Collections.Generic.ArraySortHelper<TMPro.VertexGradient>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.Color>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.RaycastHit>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.Vector2>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.Vector3>
	// System.Collections.Generic.ArraySortHelper<byte>
	// System.Collections.Generic.ArraySortHelper<float>
	// System.Collections.Generic.ArraySortHelper<int>
	// System.Collections.Generic.ArraySortHelper<object>
	// System.Collections.Generic.Comparer<DotRecast.Core.Numerics.RcVec3f>
	// System.Collections.Generic.Comparer<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.Comparer<GameMain.WorldCameraController.PositionTrace>
	// System.Collections.Generic.Comparer<System.ValueTuple<int,int,int,byte,int>>
	// System.Collections.Generic.Comparer<System.ValueTuple<int,int>>
	// System.Collections.Generic.Comparer<TMPro.VertexGradient>
	// System.Collections.Generic.Comparer<UnityEngine.Color>
	// System.Collections.Generic.Comparer<UnityEngine.RaycastHit>
	// System.Collections.Generic.Comparer<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.Comparer<UnityEngine.Vector2>
	// System.Collections.Generic.Comparer<UnityEngine.Vector3>
	// System.Collections.Generic.Comparer<byte>
	// System.Collections.Generic.Comparer<float>
	// System.Collections.Generic.Comparer<int>
	// System.Collections.Generic.Comparer<object>
	// System.Collections.Generic.Comparer<ushort>
	// System.Collections.Generic.Dictionary.Enumerator<Framework.TypeNamePair,object>
	// System.Collections.Generic.Dictionary.Enumerator<GameMain.TerrainChunkStreaming.BlockKey,float>
	// System.Collections.Generic.Dictionary.Enumerator<GameMain.TerrainChunkStreaming.BlockKey,object>
	// System.Collections.Generic.Dictionary.Enumerator<System.ValueTuple<int,int,int>,int>
	// System.Collections.Generic.Dictionary.Enumerator<System.ValueTuple<int,int>,object>
	// System.Collections.Generic.Dictionary.Enumerator<int,int>
	// System.Collections.Generic.Dictionary.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.Enumerator<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
	// System.Collections.Generic.Dictionary.Enumerator<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.Dictionary.Enumerator<object,int>
	// System.Collections.Generic.Dictionary.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.Enumerator<object,uint>
	// System.Collections.Generic.Dictionary.Enumerator<uint,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<Framework.TypeNamePair,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<GameMain.TerrainChunkStreaming.BlockKey,float>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<GameMain.TerrainChunkStreaming.BlockKey,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<System.ValueTuple<int,int,int>,int>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<System.ValueTuple<int,int>,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,int>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,int>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,uint>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<uint,object>
	// System.Collections.Generic.Dictionary.KeyCollection<Framework.TypeNamePair,object>
	// System.Collections.Generic.Dictionary.KeyCollection<GameMain.TerrainChunkStreaming.BlockKey,float>
	// System.Collections.Generic.Dictionary.KeyCollection<GameMain.TerrainChunkStreaming.BlockKey,object>
	// System.Collections.Generic.Dictionary.KeyCollection<System.ValueTuple<int,int,int>,int>
	// System.Collections.Generic.Dictionary.KeyCollection<System.ValueTuple<int,int>,object>
	// System.Collections.Generic.Dictionary.KeyCollection<int,int>
	// System.Collections.Generic.Dictionary.KeyCollection<int,object>
	// System.Collections.Generic.Dictionary.KeyCollection<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
	// System.Collections.Generic.Dictionary.KeyCollection<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.Dictionary.KeyCollection<object,int>
	// System.Collections.Generic.Dictionary.KeyCollection<object,object>
	// System.Collections.Generic.Dictionary.KeyCollection<object,uint>
	// System.Collections.Generic.Dictionary.KeyCollection<uint,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<Framework.TypeNamePair,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<GameMain.TerrainChunkStreaming.BlockKey,float>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<GameMain.TerrainChunkStreaming.BlockKey,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<System.ValueTuple<int,int,int>,int>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<System.ValueTuple<int,int>,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,int>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,int>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,uint>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<uint,object>
	// System.Collections.Generic.Dictionary.ValueCollection<Framework.TypeNamePair,object>
	// System.Collections.Generic.Dictionary.ValueCollection<GameMain.TerrainChunkStreaming.BlockKey,float>
	// System.Collections.Generic.Dictionary.ValueCollection<GameMain.TerrainChunkStreaming.BlockKey,object>
	// System.Collections.Generic.Dictionary.ValueCollection<System.ValueTuple<int,int,int>,int>
	// System.Collections.Generic.Dictionary.ValueCollection<System.ValueTuple<int,int>,object>
	// System.Collections.Generic.Dictionary.ValueCollection<int,int>
	// System.Collections.Generic.Dictionary.ValueCollection<int,object>
	// System.Collections.Generic.Dictionary.ValueCollection<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
	// System.Collections.Generic.Dictionary.ValueCollection<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.Dictionary.ValueCollection<object,int>
	// System.Collections.Generic.Dictionary.ValueCollection<object,object>
	// System.Collections.Generic.Dictionary.ValueCollection<object,uint>
	// System.Collections.Generic.Dictionary.ValueCollection<uint,object>
	// System.Collections.Generic.Dictionary<Framework.TypeNamePair,object>
	// System.Collections.Generic.Dictionary<GameMain.TerrainChunkStreaming.BlockKey,float>
	// System.Collections.Generic.Dictionary<GameMain.TerrainChunkStreaming.BlockKey,object>
	// System.Collections.Generic.Dictionary<System.ValueTuple<int,int,int>,int>
	// System.Collections.Generic.Dictionary<System.ValueTuple<int,int>,object>
	// System.Collections.Generic.Dictionary<int,int>
	// System.Collections.Generic.Dictionary<int,object>
	// System.Collections.Generic.Dictionary<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
	// System.Collections.Generic.Dictionary<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.Dictionary<object,int>
	// System.Collections.Generic.Dictionary<object,object>
	// System.Collections.Generic.Dictionary<object,uint>
	// System.Collections.Generic.Dictionary<uint,object>
	// System.Collections.Generic.EqualityComparer<Framework.TypeNamePair>
	// System.Collections.Generic.EqualityComparer<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.EqualityComparer<System.ValueTuple<int,int,int>>
	// System.Collections.Generic.EqualityComparer<System.ValueTuple<int,int>>
	// System.Collections.Generic.EqualityComparer<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
	// System.Collections.Generic.EqualityComparer<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.EqualityComparer<byte>
	// System.Collections.Generic.EqualityComparer<float>
	// System.Collections.Generic.EqualityComparer<int>
	// System.Collections.Generic.EqualityComparer<object>
	// System.Collections.Generic.EqualityComparer<uint>
	// System.Collections.Generic.EqualityComparer<ushort>
	// System.Collections.Generic.HashSet.Enumerator<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.HashSet.Enumerator<int>
	// System.Collections.Generic.HashSet.Enumerator<object>
	// System.Collections.Generic.HashSet<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.HashSet<int>
	// System.Collections.Generic.HashSet<object>
	// System.Collections.Generic.HashSetEqualityComparer<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.HashSetEqualityComparer<int>
	// System.Collections.Generic.HashSetEqualityComparer<object>
	// System.Collections.Generic.ICollection<DotRecast.Core.Numerics.RcVec3f>
	// System.Collections.Generic.ICollection<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.ICollection<GameMain.WorldCameraController.PositionTrace>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<Framework.TypeNamePair,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<GameMain.TerrainChunkStreaming.BlockKey,float>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<GameMain.TerrainChunkStreaming.BlockKey,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.ValueTuple<int,int,int>,int>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.ValueTuple<int,int>,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,int>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,int>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,uint>>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<uint,object>>
	// System.Collections.Generic.ICollection<System.ValueTuple<int,int,int,byte,int>>
	// System.Collections.Generic.ICollection<System.ValueTuple<int,int>>
	// System.Collections.Generic.ICollection<TMPro.VertexGradient>
	// System.Collections.Generic.ICollection<UnityEngine.Color>
	// System.Collections.Generic.ICollection<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.ICollection<UnityEngine.Vector2>
	// System.Collections.Generic.ICollection<UnityEngine.Vector3>
	// System.Collections.Generic.ICollection<byte>
	// System.Collections.Generic.ICollection<float>
	// System.Collections.Generic.ICollection<int>
	// System.Collections.Generic.ICollection<object>
	// System.Collections.Generic.IComparer<DotRecast.Core.Numerics.RcVec3f>
	// System.Collections.Generic.IComparer<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.IComparer<GameMain.WorldCameraController.PositionTrace>
	// System.Collections.Generic.IComparer<System.ValueTuple<int,int,int,byte,int>>
	// System.Collections.Generic.IComparer<System.ValueTuple<int,int>>
	// System.Collections.Generic.IComparer<TMPro.VertexGradient>
	// System.Collections.Generic.IComparer<UnityEngine.Color>
	// System.Collections.Generic.IComparer<UnityEngine.RaycastHit>
	// System.Collections.Generic.IComparer<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.IComparer<UnityEngine.Vector2>
	// System.Collections.Generic.IComparer<UnityEngine.Vector3>
	// System.Collections.Generic.IComparer<byte>
	// System.Collections.Generic.IComparer<float>
	// System.Collections.Generic.IComparer<int>
	// System.Collections.Generic.IComparer<object>
	// System.Collections.Generic.IEnumerable<DotRecast.Core.Numerics.RcVec3f>
	// System.Collections.Generic.IEnumerable<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.IEnumerable<GameMain.WorldCameraController.PositionTrace>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<Framework.TypeNamePair,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<GameMain.TerrainChunkStreaming.BlockKey,float>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<GameMain.TerrainChunkStreaming.BlockKey,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.ValueTuple<int,int,int>,int>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.ValueTuple<int,int>,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,int>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,int>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,uint>>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<uint,object>>
	// System.Collections.Generic.IEnumerable<System.ValueTuple<int,int,int,byte,int>>
	// System.Collections.Generic.IEnumerable<System.ValueTuple<int,int>>
	// System.Collections.Generic.IEnumerable<TMPro.VertexGradient>
	// System.Collections.Generic.IEnumerable<UnityEngine.Color>
	// System.Collections.Generic.IEnumerable<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.IEnumerable<UnityEngine.Vector2>
	// System.Collections.Generic.IEnumerable<UnityEngine.Vector3>
	// System.Collections.Generic.IEnumerable<byte>
	// System.Collections.Generic.IEnumerable<float>
	// System.Collections.Generic.IEnumerable<int>
	// System.Collections.Generic.IEnumerable<object>
	// System.Collections.Generic.IEnumerator<DotRecast.Core.Numerics.RcVec3f>
	// System.Collections.Generic.IEnumerator<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.IEnumerator<GameMain.WorldCameraController.PositionTrace>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<Framework.TypeNamePair,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<GameMain.TerrainChunkStreaming.BlockKey,float>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<GameMain.TerrainChunkStreaming.BlockKey,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.ValueTuple<int,int,int>,int>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.ValueTuple<int,int>,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,int>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,int>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,uint>>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<uint,object>>
	// System.Collections.Generic.IEnumerator<System.ValueTuple<int,int,int,byte,int>>
	// System.Collections.Generic.IEnumerator<System.ValueTuple<int,int>>
	// System.Collections.Generic.IEnumerator<TMPro.VertexGradient>
	// System.Collections.Generic.IEnumerator<UnityEngine.Color>
	// System.Collections.Generic.IEnumerator<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.IEnumerator<UnityEngine.Vector2>
	// System.Collections.Generic.IEnumerator<UnityEngine.Vector3>
	// System.Collections.Generic.IEnumerator<byte>
	// System.Collections.Generic.IEnumerator<float>
	// System.Collections.Generic.IEnumerator<int>
	// System.Collections.Generic.IEnumerator<object>
	// System.Collections.Generic.IEqualityComparer<Framework.TypeNamePair>
	// System.Collections.Generic.IEqualityComparer<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.IEqualityComparer<System.ValueTuple<int,int,int>>
	// System.Collections.Generic.IEqualityComparer<System.ValueTuple<int,int>>
	// System.Collections.Generic.IEqualityComparer<int>
	// System.Collections.Generic.IEqualityComparer<object>
	// System.Collections.Generic.IEqualityComparer<uint>
	// System.Collections.Generic.IList<DotRecast.Core.Numerics.RcVec3f>
	// System.Collections.Generic.IList<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.IList<GameMain.WorldCameraController.PositionTrace>
	// System.Collections.Generic.IList<System.ValueTuple<int,int,int,byte,int>>
	// System.Collections.Generic.IList<System.ValueTuple<int,int>>
	// System.Collections.Generic.IList<TMPro.VertexGradient>
	// System.Collections.Generic.IList<UnityEngine.Color>
	// System.Collections.Generic.IList<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.IList<UnityEngine.Vector2>
	// System.Collections.Generic.IList<UnityEngine.Vector3>
	// System.Collections.Generic.IList<byte>
	// System.Collections.Generic.IList<float>
	// System.Collections.Generic.IList<int>
	// System.Collections.Generic.IList<object>
	// System.Collections.Generic.IReadOnlyCollection<object>
	// System.Collections.Generic.IReadOnlyDictionary<int,object>
	// System.Collections.Generic.IReadOnlyDictionary<object,object>
	// System.Collections.Generic.IReadOnlyList<object>
	// System.Collections.Generic.KeyValuePair<Framework.TypeNamePair,object>
	// System.Collections.Generic.KeyValuePair<GameMain.TerrainChunkStreaming.BlockKey,float>
	// System.Collections.Generic.KeyValuePair<GameMain.TerrainChunkStreaming.BlockKey,object>
	// System.Collections.Generic.KeyValuePair<System.ValueTuple<int,int,int>,int>
	// System.Collections.Generic.KeyValuePair<System.ValueTuple<int,int>,object>
	// System.Collections.Generic.KeyValuePair<int,int>
	// System.Collections.Generic.KeyValuePair<int,object>
	// System.Collections.Generic.KeyValuePair<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
	// System.Collections.Generic.KeyValuePair<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.KeyValuePair<object,int>
	// System.Collections.Generic.KeyValuePair<object,object>
	// System.Collections.Generic.KeyValuePair<object,uint>
	// System.Collections.Generic.KeyValuePair<uint,object>
	// System.Collections.Generic.LinkedList.Enumerator<object>
	// System.Collections.Generic.LinkedList<object>
	// System.Collections.Generic.LinkedListNode<object>
	// System.Collections.Generic.List.Enumerator<DotRecast.Core.Numerics.RcVec3f>
	// System.Collections.Generic.List.Enumerator<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.List.Enumerator<GameMain.WorldCameraController.PositionTrace>
	// System.Collections.Generic.List.Enumerator<System.ValueTuple<int,int,int,byte,int>>
	// System.Collections.Generic.List.Enumerator<System.ValueTuple<int,int>>
	// System.Collections.Generic.List.Enumerator<TMPro.VertexGradient>
	// System.Collections.Generic.List.Enumerator<UnityEngine.Color>
	// System.Collections.Generic.List.Enumerator<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.List.Enumerator<UnityEngine.Vector2>
	// System.Collections.Generic.List.Enumerator<UnityEngine.Vector3>
	// System.Collections.Generic.List.Enumerator<byte>
	// System.Collections.Generic.List.Enumerator<float>
	// System.Collections.Generic.List.Enumerator<int>
	// System.Collections.Generic.List.Enumerator<object>
	// System.Collections.Generic.List<DotRecast.Core.Numerics.RcVec3f>
	// System.Collections.Generic.List<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.List<GameMain.WorldCameraController.PositionTrace>
	// System.Collections.Generic.List<System.ValueTuple<int,int,int,byte,int>>
	// System.Collections.Generic.List<System.ValueTuple<int,int>>
	// System.Collections.Generic.List<TMPro.VertexGradient>
	// System.Collections.Generic.List<UnityEngine.Color>
	// System.Collections.Generic.List<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.List<UnityEngine.Vector2>
	// System.Collections.Generic.List<UnityEngine.Vector3>
	// System.Collections.Generic.List<byte>
	// System.Collections.Generic.List<float>
	// System.Collections.Generic.List<int>
	// System.Collections.Generic.List<object>
	// System.Collections.Generic.ObjectComparer<DotRecast.Core.Numerics.RcVec3f>
	// System.Collections.Generic.ObjectComparer<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.ObjectComparer<GameMain.WorldCameraController.PositionTrace>
	// System.Collections.Generic.ObjectComparer<System.ValueTuple<int,int,int,byte,int>>
	// System.Collections.Generic.ObjectComparer<System.ValueTuple<int,int>>
	// System.Collections.Generic.ObjectComparer<TMPro.VertexGradient>
	// System.Collections.Generic.ObjectComparer<UnityEngine.Color>
	// System.Collections.Generic.ObjectComparer<UnityEngine.RaycastHit>
	// System.Collections.Generic.ObjectComparer<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.ObjectComparer<UnityEngine.Vector2>
	// System.Collections.Generic.ObjectComparer<UnityEngine.Vector3>
	// System.Collections.Generic.ObjectComparer<byte>
	// System.Collections.Generic.ObjectComparer<float>
	// System.Collections.Generic.ObjectComparer<int>
	// System.Collections.Generic.ObjectComparer<object>
	// System.Collections.Generic.ObjectComparer<ushort>
	// System.Collections.Generic.ObjectEqualityComparer<Framework.TypeNamePair>
	// System.Collections.Generic.ObjectEqualityComparer<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<int,int,int>>
	// System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<int,int>>
	// System.Collections.Generic.ObjectEqualityComparer<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
	// System.Collections.Generic.ObjectEqualityComparer<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.Generic.ObjectEqualityComparer<byte>
	// System.Collections.Generic.ObjectEqualityComparer<float>
	// System.Collections.Generic.ObjectEqualityComparer<int>
	// System.Collections.Generic.ObjectEqualityComparer<object>
	// System.Collections.Generic.ObjectEqualityComparer<uint>
	// System.Collections.Generic.ObjectEqualityComparer<ushort>
	// System.Collections.Generic.Queue.Enumerator<object>
	// System.Collections.Generic.Queue<object>
	// System.Collections.Generic.Stack.Enumerator<object>
	// System.Collections.Generic.Stack<object>
	// System.Collections.ObjectModel.ReadOnlyCollection<DotRecast.Core.Numerics.RcVec3f>
	// System.Collections.ObjectModel.ReadOnlyCollection<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Collections.ObjectModel.ReadOnlyCollection<GameMain.WorldCameraController.PositionTrace>
	// System.Collections.ObjectModel.ReadOnlyCollection<System.ValueTuple<int,int,int,byte,int>>
	// System.Collections.ObjectModel.ReadOnlyCollection<System.ValueTuple<int,int>>
	// System.Collections.ObjectModel.ReadOnlyCollection<TMPro.VertexGradient>
	// System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Color>
	// System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Vector2>
	// System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Vector3>
	// System.Collections.ObjectModel.ReadOnlyCollection<byte>
	// System.Collections.ObjectModel.ReadOnlyCollection<float>
	// System.Collections.ObjectModel.ReadOnlyCollection<int>
	// System.Collections.ObjectModel.ReadOnlyCollection<object>
	// System.Comparison<DotRecast.Core.Numerics.RcVec3f>
	// System.Comparison<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Comparison<GameMain.WorldCameraController.PositionTrace>
	// System.Comparison<System.ValueTuple<int,int,int,byte,int>>
	// System.Comparison<System.ValueTuple<int,int>>
	// System.Comparison<TMPro.VertexGradient>
	// System.Comparison<UnityEngine.Color>
	// System.Comparison<UnityEngine.RaycastHit>
	// System.Comparison<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Comparison<UnityEngine.Vector2>
	// System.Comparison<UnityEngine.Vector3>
	// System.Comparison<byte>
	// System.Comparison<float>
	// System.Comparison<int>
	// System.Comparison<object>
	// System.Func<System.Threading.Tasks.VoidTaskResult>
	// System.Func<System.ValueTuple<int,int,int,byte,int>,byte>
	// System.Func<System.ValueTuple<int,int,int,byte,int>,int>
	// System.Func<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
	// System.Func<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// System.Func<int,byte>
	// System.Func<int,int,int,byte>
	// System.Func<int>
	// System.Func<object,System.Threading.Tasks.VoidTaskResult>
	// System.Func<object,UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// System.Func<object,byte>
	// System.Func<object,int,int,object>
	// System.Func<object,int>
	// System.Func<object,object,object>
	// System.Func<object,object>
	// System.Func<object>
	// System.IEquatable<Framework.TypeNamePair>
	// System.IEquatable<object>
	// System.IEquatable<uint>
	// System.Linq.Buffer<int>
	// System.Linq.Buffer<object>
	// System.Linq.Enumerable.<RepeatIterator>d__117<int>
	// System.Linq.Enumerable.Iterator<System.ValueTuple<int,int,int,byte,int>>
	// System.Linq.Enumerable.Iterator<int>
	// System.Linq.Enumerable.Iterator<object>
	// System.Linq.Enumerable.WhereArrayIterator<object>
	// System.Linq.Enumerable.WhereEnumerableIterator<int>
	// System.Linq.Enumerable.WhereEnumerableIterator<object>
	// System.Linq.Enumerable.WhereListIterator<object>
	// System.Linq.Enumerable.WhereSelectArrayIterator<System.ValueTuple<int,int,int,byte,int>,int>
	// System.Linq.Enumerable.WhereSelectEnumerableIterator<System.ValueTuple<int,int,int,byte,int>,int>
	// System.Linq.Enumerable.WhereSelectListIterator<System.ValueTuple<int,int,int,byte,int>,int>
	// System.Nullable<byte>
	// System.Nullable<int>
	// System.Predicate<DotRecast.Core.Numerics.RcVec3f>
	// System.Predicate<GameMain.TerrainChunkStreaming.BlockKey>
	// System.Predicate<GameMain.WorldCameraController.PositionTrace>
	// System.Predicate<System.ValueTuple<int,int,int,byte,int>>
	// System.Predicate<System.ValueTuple<int,int>>
	// System.Predicate<TMPro.VertexGradient>
	// System.Predicate<UnityEngine.Color>
	// System.Predicate<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
	// System.Predicate<UnityEngine.Vector2>
	// System.Predicate<UnityEngine.Vector3>
	// System.Predicate<byte>
	// System.Predicate<float>
	// System.Predicate<int>
	// System.Predicate<object>
	// System.ReadOnlySpan<DotRecast.Detour.DtStraightPath>
	// System.ReadOnlySpan<NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// System.ReadOnlySpan<UnityEngine.jvalue>
	// System.ReadOnlySpan<byte>
	// System.ReadOnlySpan<int>
	// System.ReadOnlySpan<long>
	// System.ReadOnlySpan<object>
	// System.ReadOnlySpan<uint>
	// System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.Threading.Tasks.VoidTaskResult>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.Threading.Tasks.VoidTaskResult>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// System.Runtime.CompilerServices.ConfiguredTaskAwaitable<object>
	// System.Runtime.CompilerServices.TaskAwaiter<System.Threading.Tasks.VoidTaskResult>
	// System.Runtime.CompilerServices.TaskAwaiter<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// System.Runtime.CompilerServices.TaskAwaiter<object>
	// System.Span.Enumerator<DotRecast.Detour.DtStraightPath>
	// System.Span.Enumerator<NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// System.Span.Enumerator<UnityEngine.jvalue>
	// System.Span.Enumerator<byte>
	// System.Span.Enumerator<int>
	// System.Span.Enumerator<long>
	// System.Span.Enumerator<object>
	// System.Span.Enumerator<uint>
	// System.Span<DotRecast.Detour.DtStraightPath>
	// System.Span<NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// System.Span<UnityEngine.jvalue>
	// System.Span<byte>
	// System.Span<int>
	// System.Span<long>
	// System.Span<object>
	// System.Span<uint>
	// System.Threading.Tasks.ContinuationTaskFromResultTask<System.Threading.Tasks.VoidTaskResult>
	// System.Threading.Tasks.ContinuationTaskFromResultTask<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// System.Threading.Tasks.ContinuationTaskFromResultTask<object>
	// System.Threading.Tasks.Task<System.Threading.Tasks.VoidTaskResult>
	// System.Threading.Tasks.Task<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// System.Threading.Tasks.Task<object>
	// System.Threading.Tasks.TaskCompletionSource<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// System.Threading.Tasks.TaskCompletionSource<object>
	// System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<System.Threading.Tasks.VoidTaskResult>
	// System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// System.Threading.Tasks.TaskFactory.<>c__DisplayClass35_0<object>
	// System.Threading.Tasks.TaskFactory<System.Threading.Tasks.VoidTaskResult>
	// System.Threading.Tasks.TaskFactory<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// System.Threading.Tasks.TaskFactory<object>
	// System.ValueTuple<int,int,int,byte,int>
	// System.ValueTuple<int,int,int>
	// System.ValueTuple<int,int>
	// System.ValueTuple<ushort,ushort,ushort>
	// Unity.Collections.FixedList128Bytes.Enumerator<int>
	// Unity.Collections.FixedList128Bytes<int>
	// Unity.Collections.FixedList32Bytes.Enumerator<int>
	// Unity.Collections.FixedList32Bytes<int>
	// Unity.Collections.FixedList4096Bytes.Enumerator<int>
	// Unity.Collections.FixedList4096Bytes<int>
	// Unity.Collections.FixedList512Bytes.Enumerator<int>
	// Unity.Collections.FixedList512Bytes<int>
	// Unity.Collections.FixedList64Bytes.Enumerator<int>
	// Unity.Collections.FixedList64Bytes<int>
	// Unity.Collections.LowLevel.Unsafe.UnsafeList.ParallelReader<int>
	// Unity.Collections.LowLevel.Unsafe.UnsafeList.ParallelWriter<int>
	// Unity.Collections.LowLevel.Unsafe.UnsafeList<int>
	// Unity.Collections.LowLevel.Unsafe.UnsafeParallelHashMap<uint,int>
	// Unity.Collections.LowLevel.Unsafe.UnsafeParallelHashMapBase<uint,NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// Unity.Collections.LowLevel.Unsafe.UnsafeParallelHashMapBase<uint,int>
	// Unity.Collections.LowLevel.Unsafe.UnsafeParallelMultiHashMap<uint,NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// Unity.Collections.NativeArray.Enumerator<NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// Unity.Collections.NativeArray.Enumerator<byte>
	// Unity.Collections.NativeArray.Enumerator<int>
	// Unity.Collections.NativeArray.Enumerator<uint>
	// Unity.Collections.NativeArray.ReadOnly.Enumerator<NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// Unity.Collections.NativeArray.ReadOnly.Enumerator<byte>
	// Unity.Collections.NativeArray.ReadOnly.Enumerator<int>
	// Unity.Collections.NativeArray.ReadOnly.Enumerator<uint>
	// Unity.Collections.NativeArray.ReadOnly<NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// Unity.Collections.NativeArray.ReadOnly<byte>
	// Unity.Collections.NativeArray.ReadOnly<int>
	// Unity.Collections.NativeArray.ReadOnly<uint>
	// Unity.Collections.NativeArray<NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// Unity.Collections.NativeArray<byte>
	// Unity.Collections.NativeArray<int>
	// Unity.Collections.NativeArray<uint>
	// Unity.Collections.NativeKeyValueArrays<uint,NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// Unity.Collections.NativeKeyValueArrays<uint,int>
	// Unity.Collections.NativeList.ParallelWriter<int>
	// Unity.Collections.NativeList<int>
	// Unity.Collections.NativeParallelHashMap<uint,int>
	// Unity.Collections.NativeParallelMultiHashMap.Enumerator<uint,NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// Unity.Collections.NativeParallelMultiHashMap<uint,NativeTrees.NativeQuadtree.ObjWrapper<int>>
	// UnityEngine.AddressableAssets.AddressablesImpl.<>c__DisplayClass78_0<object>
	// UnityEngine.AddressableAssets.AddressablesImpl.<>c__DisplayClass79_0<object>
	// UnityEngine.AddressableAssets.AddressablesImpl.<>c__DisplayClass88_0<object>
	// UnityEngine.AddressableAssets.AddressablesImpl.<>c__DisplayClass89_0<object>
	// UnityEngine.AddressableAssets.AddressablesImpl.<>c__DisplayClass91_0<object>
	// UnityEngine.Events.InvokableCall<int>
	// UnityEngine.Events.UnityAction<int>
	// UnityEngine.Events.UnityEvent<int>
	// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationBase.<>c__DisplayClass60_0<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationBase.<>c__DisplayClass60_0<object>
	// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationBase.<>c__DisplayClass61_0<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationBase.<>c__DisplayClass61_0<object>
	// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationBase<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationBase<object>
	// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle.<>c<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle.<>c<object>
	// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance>
	// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>
	// UnityEngine.ResourceManagement.ChainOperationTypelessDepedency<object>
	// UnityEngine.ResourceManagement.ResourceManager.<>c__DisplayClass100_0<object>
	// UnityEngine.ResourceManagement.ResourceManager.CompletedOperation<object>
	// UnityEngine.ResourceManagement.Util.GlobalLinkedListNodeCache<object>
	// UnityEngine.ResourceManagement.Util.LinkedListNodeCache<object>
	// }}

	public void RefMethods()
	{
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,GameEntry.LoginSession.<LoginAsync>d__22>(System.Runtime.CompilerServices.TaskAwaiter&,GameEntry.LoginSession.<LoginAsync>d__22&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<GameEntry.LoginSession.<LoginAsync>d__22>(GameEntry.LoginSession.<LoginAsync>d__22&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,GameEntry.GameEntryMgr.<Entry>d__0>(Cysharp.Threading.Tasks.UniTask.Awaiter&,GameEntry.GameEntryMgr.<Entry>d__0&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,GameEntry.UIGameEntryLogin.<LoginAsync>d__11>(Cysharp.Threading.Tasks.UniTask.Awaiter&,GameEntry.UIGameEntryLogin.<LoginAsync>d__11&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,GameMain.GameMainEntryMgr.<Entry>d__0>(Cysharp.Threading.Tasks.UniTask.Awaiter&,GameMain.GameMainEntryMgr.<Entry>d__0&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.YieldAwaitable.Awaiter,GameMain.GameMainEntryMgr.<Entry>d__0>(Cysharp.Threading.Tasks.YieldAwaitable.Awaiter&,GameMain.GameMainEntryMgr.<Entry>d__0&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<GameEntry.GameEntryMgr.<Entry>d__0>(GameEntry.GameEntryMgr.<Entry>d__0&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<GameEntry.UIGameEntryLogin.<LoginAsync>d__11>(GameEntry.UIGameEntryLogin.<LoginAsync>d__11&)
		// System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<GameMain.GameMainEntryMgr.<Entry>d__0>(GameMain.GameMainEntryMgr.<Entry>d__0&)
		// System.Void NativeTrees.NativeQuadtree<int>.Range<NativeTrees.NativeQuadtreeExtensions.RangeAABBVisitor<int>>(NativeTrees.AABB2D&,NativeTrees.NativeQuadtreeExtensions.RangeAABBVisitor<int>&)
		// bool NativeTrees.NativeQuadtree<int>.Range<NativeTrees.NativeQuadtreeExtensions.RangeAABBVisitor<int>>(NativeTrees.AABB2D&,uint,NativeTrees.NativeQuadtree.QuarterSizeBounds<int>&,int,NativeTrees.NativeQuadtreeExtensions.RangeAABBVisitor<int>&,int)
		// bool NativeTrees.NativeQuadtree<int>.RangeNext<NativeTrees.NativeQuadtreeExtensions.RangeAABBVisitor<int>>(NativeTrees.AABB2D&,uint,NativeTrees.NativeQuadtree.QuarterSizeBounds<int>&,NativeTrees.NativeQuadtreeExtensions.RangeAABBVisitor<int>&,int)
		// System.Void NativeTrees.NativeQuadtreeExtensions.RangeAABB<int>(NativeTrees.NativeQuadtree<int>,NativeTrees.AABB2D,Unity.Collections.NativeList<int>)
		// object Newtonsoft.Json.JsonConvert.DeserializeObject<object>(string)
		// object Newtonsoft.Json.JsonConvert.DeserializeObject<object>(string,Newtonsoft.Json.JsonSerializerSettings)
		// object System.Activator.CreateInstance<object>()
		// byte[] System.Array.Empty<byte>()
		// float[] System.Array.Empty<float>()
		// int[] System.Array.Empty<int>()
		// object[] System.Array.Empty<object>()
		// System.Void System.Array.Fill<int>(int[],int)
		// System.Void System.Array.Sort<UnityEngine.RaycastHit>(UnityEngine.RaycastHit[],System.Comparison<UnityEngine.RaycastHit>)
		// object System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int,object>(System.Collections.Generic.IReadOnlyDictionary<int,object>,int)
		// object System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int,object>(System.Collections.Generic.IReadOnlyDictionary<int,object>,int,object)
		// object System.Collections.Generic.CollectionExtensions.GetValueOrDefault<object,object>(System.Collections.Generic.IReadOnlyDictionary<object,object>,object)
		// object System.Collections.Generic.CollectionExtensions.GetValueOrDefault<object,object>(System.Collections.Generic.IReadOnlyDictionary<object,object>,object,object)
		// object System.Linq.Enumerable.First<object>(System.Collections.Generic.IEnumerable<object>,System.Func<object,bool>)
		// object System.Linq.Enumerable.FirstOrDefault<object>(System.Collections.Generic.IEnumerable<object>,System.Func<object,bool>)
		// System.Collections.Generic.IEnumerable<int> System.Linq.Enumerable.Repeat<int>(int,int)
		// System.Collections.Generic.IEnumerable<int> System.Linq.Enumerable.RepeatIterator<int>(int,int)
		// System.Collections.Generic.IEnumerable<int> System.Linq.Enumerable.Select<System.ValueTuple<int,int,int,byte,int>,int>(System.Collections.Generic.IEnumerable<System.ValueTuple<int,int,int,byte,int>>,System.Func<System.ValueTuple<int,int,int,byte,int>,int>)
		// int[] System.Linq.Enumerable.ToArray<int>(System.Collections.Generic.IEnumerable<int>)
		// object[] System.Linq.Enumerable.ToArray<object>(System.Collections.Generic.IEnumerable<object>)
		// System.Collections.Generic.List<object> System.Linq.Enumerable.ToList<object>(System.Collections.Generic.IEnumerable<object>)
		// System.Collections.Generic.IEnumerable<object> System.Linq.Enumerable.Where<object>(System.Collections.Generic.IEnumerable<object>,System.Func<object,bool>)
		// System.Collections.Generic.IEnumerable<int> System.Linq.Enumerable.Iterator<System.ValueTuple<int,int,int,byte,int>>.Select<int>(System.Func<System.ValueTuple<int,int,int,byte,int>,int>)
		// System.Span<long> System.MemoryExtensions.AsSpan<long>(long[],int,int)
		// System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,Framework.NetworkMgr.<ConnectAsync>d__3>(System.Runtime.CompilerServices.TaskAwaiter&,Framework.NetworkMgr.<ConnectAsync>d__3&)
		// System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,Framework.TcpInstance.<ConnectAsync>d__22>(System.Runtime.CompilerServices.TaskAwaiter&,Framework.TcpInstance.<ConnectAsync>d__22&)
		// System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,TestRuntime.ClientNet.<Start>d__3>(System.Runtime.CompilerServices.TaskAwaiter&,TestRuntime.ClientNet.<Start>d__3&)
		// System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,Framework.TcpInstance.Connecter.<ConnectAsync>d__8>(System.Runtime.CompilerServices.TaskAwaiter<object>&,Framework.TcpInstance.Connecter.<ConnectAsync>d__8&)
		// System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,Framework.NetworkMgr.<ConnectAsync>d__3>(System.Runtime.CompilerServices.TaskAwaiter&,Framework.NetworkMgr.<ConnectAsync>d__3&)
		// System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,Framework.TcpInstance.<ConnectAsync>d__22>(System.Runtime.CompilerServices.TaskAwaiter&,Framework.TcpInstance.<ConnectAsync>d__22&)
		// System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter,TestRuntime.ClientNet.<Start>d__3>(System.Runtime.CompilerServices.TaskAwaiter&,TestRuntime.ClientNet.<Start>d__3&)
		// System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Threading.Tasks.VoidTaskResult>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,Framework.TcpInstance.Connecter.<ConnectAsync>d__8>(System.Runtime.CompilerServices.TaskAwaiter<object>&,Framework.TcpInstance.Connecter.<ConnectAsync>d__8&)
		// System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<Framework.NetworkMgr.<ConnectAsync>d__3>(Framework.NetworkMgr.<ConnectAsync>d__3&)
		// System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<Framework.TcpInstance.<ConnectAsync>d__22>(Framework.TcpInstance.<ConnectAsync>d__22&)
		// System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<Framework.TcpInstance.Connecter.<ConnectAsync>d__8>(Framework.TcpInstance.Connecter.<ConnectAsync>d__8&)
		// System.Void System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<TestRuntime.ClientNet.<Start>d__3>(TestRuntime.ClientNet.<Start>d__3&)
		// object& System.Runtime.CompilerServices.Unsafe.As<object,object>(object&)
		// System.Void* System.Runtime.CompilerServices.Unsafe.AsPointer<object>(object&)
		// System.Void* Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<byte>(Unity.Collections.NativeArray.ReadOnly<byte>)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<object>(UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<object>(object)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<System.Collections.Generic.IList<object>> UnityEngine.AddressableAssets.Addressables.LoadAssetsAsync<object>(System.Collections.Generic.IList<UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation>,System.Action<object>)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<System.Collections.Generic.IList<object>> UnityEngine.AddressableAssets.Addressables.LoadAssetsAsync<object>(System.Collections.IEnumerable,System.Action<object>,UnityEngine.AddressableAssets.Addressables.MergeMode)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<System.Collections.Generic.IList<object>> UnityEngine.AddressableAssets.Addressables.LoadAssetsAsync<object>(object,System.Action<object>)
		// System.Void UnityEngine.AddressableAssets.Addressables.Release<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>)
		// System.Void UnityEngine.AddressableAssets.Addressables.Release<object>(object)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetAsync<object>(UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetAsync<object>(object)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetWithChain<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetWithChain<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,object)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<System.Collections.Generic.IList<object>> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetsAsync<object>(System.Collections.Generic.IList<UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation>,System.Action<object>,bool)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<System.Collections.Generic.IList<object>> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetsAsync<object>(System.Collections.IEnumerable,System.Action<object>,UnityEngine.AddressableAssets.Addressables.MergeMode,bool)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<System.Collections.Generic.IList<object>> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetsAsync<object>(object,System.Action<object>,bool)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<System.Collections.Generic.IList<object>> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetsWithChain<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,System.Collections.Generic.IList<UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation>,System.Action<object>,bool)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<System.Collections.Generic.IList<object>> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetsWithChain<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,System.Collections.IEnumerable,System.Action<object>,UnityEngine.AddressableAssets.Addressables.MergeMode,bool)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<System.Collections.Generic.IList<object>> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetsWithChain<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,object,System.Action<object>,bool)
		// System.Void UnityEngine.AddressableAssets.AddressablesImpl.Release<object>(object)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.AddressablesImpl.TrackHandle<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>)
		// int UnityEngine.AndroidJNIHelper.ConvertFromJNIArray<int>(System.IntPtr)
		// object UnityEngine.AndroidJNIHelper.ConvertFromJNIArray<object>(System.IntPtr)
		// System.IntPtr UnityEngine.AndroidJNIHelper.GetFieldID<int>(System.IntPtr,string,bool)
		// System.IntPtr UnityEngine.AndroidJNIHelper.GetFieldID<object>(System.IntPtr,string,bool)
		// System.IntPtr UnityEngine.AndroidJNIHelper.GetMethodID<int>(System.IntPtr,string,object[],bool)
		// System.IntPtr UnityEngine.AndroidJNIHelper.GetMethodID<object>(System.IntPtr,string,object[],bool)
		// object UnityEngine.AndroidJavaObject.Call<object>(string,object[])
		// int UnityEngine.AndroidJavaObject.CallStatic<int>(string,object[])
		// int UnityEngine.AndroidJavaObject.FromJavaArrayDeleteLocalRef<int>(System.IntPtr)
		// object UnityEngine.AndroidJavaObject.FromJavaArrayDeleteLocalRef<object>(System.IntPtr)
		// object UnityEngine.AndroidJavaObject.Get<object>(string)
		// int UnityEngine.AndroidJavaObject.GetStatic<int>(string)
		// object UnityEngine.AndroidJavaObject.GetStatic<object>(string)
		// object UnityEngine.AndroidJavaObject._Call<object>(System.IntPtr,object[])
		// object UnityEngine.AndroidJavaObject._Call<object>(string,object[])
		// int UnityEngine.AndroidJavaObject._CallStatic<int>(System.IntPtr,object[])
		// int UnityEngine.AndroidJavaObject._CallStatic<int>(string,object[])
		// object UnityEngine.AndroidJavaObject._Get<object>(System.IntPtr)
		// object UnityEngine.AndroidJavaObject._Get<object>(string)
		// int UnityEngine.AndroidJavaObject._GetStatic<int>(System.IntPtr)
		// int UnityEngine.AndroidJavaObject._GetStatic<int>(string)
		// object UnityEngine.AndroidJavaObject._GetStatic<object>(System.IntPtr)
		// object UnityEngine.AndroidJavaObject._GetStatic<object>(string)
		// object UnityEngine.Component.GetComponent<object>()
		// object UnityEngine.Component.GetComponentInChildren<object>()
		// object UnityEngine.Component.GetComponentInChildren<object>(bool)
		// object UnityEngine.Component.GetComponentInParent<object>()
		// object[] UnityEngine.Component.GetComponentsInChildren<object>(bool)
		// object UnityEngine.GameObject.AddComponent<object>()
		// object UnityEngine.GameObject.GetComponent<object>()
		// object[] UnityEngine.GameObject.GetComponentsInChildren<object>(bool)
		// object UnityEngine.JsonUtility.FromJson<object>(string)
		// object UnityEngine.Object.FindObjectOfType<object>()
		// object[] UnityEngine.Object.FindObjectsOfType<object>(bool)
		// object UnityEngine.Object.Instantiate<object>(object)
		// object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Transform)
		// object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Transform,bool)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle.Convert<object>()
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.ResourceManager.CreateChainOperation<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,System.Func<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.ResourceManager.CreateChainOperation<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,System.Func<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>,bool)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.ResourceManager.CreateCompletedOperation<object>(object,string)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.ResourceManager.CreateCompletedOperationInternal<object>(object,bool,System.Exception,bool)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.ResourceManager.CreateCompletedOperationWithException<object>(object,System.Exception)
		// object UnityEngine.ResourceManagement.ResourceManager.CreateOperation<object>(System.Type,int,UnityEngine.ResourceManagement.Util.IOperationCacheKey,System.Action<UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation>)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.ResourceManager.ProvideResource<object>(UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<System.Collections.Generic.IList<object>> UnityEngine.ResourceManagement.ResourceManager.ProvideResources<object>(System.Collections.Generic.IList<UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation>,bool,System.Action<object>)
		// UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.ResourceManager.StartOperation<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationBase<object>,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle)
		// object[] UnityEngine.Resources.ConvertObjects<object>(UnityEngine.Object[])
		// object UnityEngine.Resources.Load<object>(string)
		// int UnityEngine._AndroidJNIHelper.ConvertFromJNIArray<int>(System.IntPtr)
		// object UnityEngine._AndroidJNIHelper.ConvertFromJNIArray<object>(System.IntPtr)
		// System.IntPtr UnityEngine._AndroidJNIHelper.GetFieldID<int>(System.IntPtr,string,bool)
		// System.IntPtr UnityEngine._AndroidJNIHelper.GetFieldID<object>(System.IntPtr,string,bool)
		// System.IntPtr UnityEngine._AndroidJNIHelper.GetMethodID<int>(System.IntPtr,string,object[],bool)
		// System.IntPtr UnityEngine._AndroidJNIHelper.GetMethodID<object>(System.IntPtr,string,object[],bool)
		// string UnityEngine._AndroidJNIHelper.GetSignature<int>(object[])
		// string UnityEngine._AndroidJNIHelper.GetSignature<object>(object[])
		// string string.Join<object>(string,System.Collections.Generic.IEnumerable<object>)
		// string string.JoinCore<object>(System.Char*,int,System.Collections.Generic.IEnumerable<object>)
	}
}