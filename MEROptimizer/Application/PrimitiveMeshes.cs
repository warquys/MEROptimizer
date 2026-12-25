using AdminToys;
using UnityEngine;
#if SCPSL15
using System.Collections.Generic;
using FastResources;
#endif

namespace MEROptimizer.Application
{
  /// <summary>
  /// Meshes of the primitives, used by the server side colliders.
  /// </summary>
  internal static class PrimitiveMeshes
  {
#if SCPSL15
    // 15.0 removed PrimitiveObjectToy.PrimitiveTypeToMesh: the meshes are game assets listed in the resource database.
    private static readonly Dictionary<PrimitiveToyType, Mesh> Meshes = new Dictionary<PrimitiveToyType, Mesh>();

    public static Mesh Get(PrimitiveToyType type)
    {
      if (!Meshes.TryGetValue(type, out Mesh mesh) || mesh == null)
      {
        mesh = FastResourcesDatabase.GetFirst<PrimitiveToyMeshPair>(pair => pair.Type == type)?.Mesh;
        Meshes[type] = mesh;
      }

      return mesh;
    }
#else
    public static Mesh Get(PrimitiveType type) => PrimitiveObjectToy.PrimitiveTypeToMesh[type];
#endif
  }
}
