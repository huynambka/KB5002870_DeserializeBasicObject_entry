using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class CubeDef : IDisposable, IMetadataObject
{
	private string m_mpCubeName;

	private InternalMetadataObject m_mpInternalMetadataObject;

	private DimensionCollection m_mpDimensionCollection;

	private KpiCollection m_mpKpiCollection;

	private MeasureCollection m_mpMeasureCollection;

	private NamedSetCollection m_mpNamedSetCollection;

	public PropertyCollection Properties
	{
		get
		{
			ResolveSchemaRowset();
			return m_mpInternalMetadataObject.GetProperties();
		}
	}

	public MeasureCollection Measures
	{
		get
		{
			ResolveSchemaRowset();
			if (null == m_mpMeasureCollection)
			{
				m_mpMeasureCollection = new MeasureCollection(this);
			}
			return m_mpMeasureCollection;
		}
	}

	public NamedSetCollection NamedSets
	{
		get
		{
			ResolveSchemaRowset();
			if (null == m_mpNamedSetCollection)
			{
				m_mpNamedSetCollection = new NamedSetCollection(this);
			}
			return m_mpNamedSetCollection;
		}
	}

	public KpiCollection Kpis
	{
		get
		{
			ResolveSchemaRowset();
			if (null == m_mpKpiCollection)
			{
				m_mpKpiCollection = new KpiCollection(this);
			}
			return m_mpKpiCollection;
		}
	}

	public DimensionCollection Dimensions
	{
		get
		{
			ResolveSchemaRowset();
			if (null == m_mpDimensionCollection)
			{
				m_mpDimensionCollection = new DimensionCollection(this);
			}
			return m_mpDimensionCollection;
		}
	}

	public unsafe CubeType Type
	{
		get
		{
			//IL_0054: Expected I, but got I8
			//IL_0098: Expected I, but got I8
			//The blocks IL_0040, IL_0045, IL_0048, IL_0069, IL_006b, IL_0074, IL_007a, IL_0084, IL_0089, IL_008c, IL_0090, IL_0096, IL_00ad, IL_00af are reachable both inside and outside the pinned region starting at IL_0030. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_0084, IL_0089, IL_008c, IL_00ad, IL_00af are reachable both inside and outside the pinned region starting at IL_0074. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_0084, IL_0089, IL_008c, IL_00ad, IL_00af are reachable both inside and outside the pinned region starting at IL_0074. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			ResolveSchemaRowset();
			ref byte reference = ref *(byte*)m_mpInternalMetadataObject.GetPropertyString(3);
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
			}
			fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
			{
				ushort* ptr2 = (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_19JKGENFOA_0040_003F_0024AAC_003F_0024AAU_003F_0024AAB_003F_0024AAE_003F_0024AA_003F_0024AA_0040);
				ref char reference2;
				ref char reference3;
				fixed (char* ptr3 = &System.Runtime.CompilerServices.Unsafe.AsRef<char>(ptr))
				{
					short num = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr3);
					short num2 = 67;
					if (num < 67 || num > num2)
					{
						ushort* ptr4 = (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BE_0040BDPJHNFL_0040_003F_0024AAD_003F_0024AAI_003F_0024AAM_003F_0024AAE_003F_0024AAN_003F_0024AAS_003F_0024AAI_003F_0024AAO_003F_0024AAN_003F_0024AA_003F_0024AA_0040);
						fixed (char* ptr5 = &System.Runtime.CompilerServices.Unsafe.AsRef<char>(ptr))
						{
							short num3 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr5);
							short num4 = 68;
							if (num3 < 68 || num3 > num4)
							{
								return CubeType.Unknown;
							}
							if (num3 == 0)
							{
								return CubeType.Dimension;
							}
							reference2 = ref *ptr5;
						}
						while (true)
						{
							fixed (char* ptr5 = &System.Runtime.CompilerServices.Unsafe.Add(ref reference2, 1))
							{
								ptr4 = (ushort*)((ulong)(nint)ptr4 + 2uL);
								short num3 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr5);
								short num4 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr4);
								if (num3 >= num4 && num3 <= num4)
								{
									if (num3 == 0)
									{
										return CubeType.Dimension;
									}
									reference2 = ref *ptr5;
									continue;
								}
								return CubeType.Unknown;
							}
						}
					}
					if (num == 0)
					{
						return CubeType.Cube;
					}
					reference3 = ref *ptr3;
				}
				while (true)
				{
					fixed (char* ptr3 = &System.Runtime.CompilerServices.Unsafe.Add(ref reference3, 1))
					{
						ptr2 = (ushort*)((ulong)(nint)ptr2 + 2uL);
						short num = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr3);
						short num2 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr2);
						if (num >= num2 && num <= num2)
						{
							if (num == 0)
							{
								return CubeType.Cube;
							}
							reference3 = ref *ptr3;
							continue;
						}
						ushort* ptr4 = (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BE_0040BDPJHNFL_0040_003F_0024AAD_003F_0024AAI_003F_0024AAM_003F_0024AAE_003F_0024AAN_003F_0024AAS_003F_0024AAI_003F_0024AAO_003F_0024AAN_003F_0024AA_003F_0024AA_0040);
						fixed (char* ptr5 = &System.Runtime.CompilerServices.Unsafe.AsRef<char>(ptr))
						{
							short num3 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr5);
							short num4 = 68;
							if (num3 < 68 || num3 > num4)
							{
								return CubeType.Unknown;
							}
							if (num3 == 0)
							{
								return CubeType.Dimension;
							}
							reference2 = ref *ptr5;
						}
						while (true)
						{
							fixed (char* ptr5 = &System.Runtime.CompilerServices.Unsafe.Add(ref reference2, 1))
							{
								ptr4 = (ushort*)((ulong)(nint)ptr4 + 2uL);
								short num3 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr5);
								short num4 = System.Runtime.CompilerServices.Unsafe.ReadUnaligned<short>(ptr4);
								if (num3 >= num4 && num3 <= num4)
								{
									if (num3 == 0)
									{
										return CubeType.Dimension;
									}
									reference2 = ref *ptr5;
									continue;
								}
								return CubeType.Unknown;
							}
						}
					}
				}
			}
		}
	}

	public DateTime LastProcessed
	{
		get
		{
			ResolveSchemaRowset();
			return m_mpInternalMetadataObject.GetPropertyTime(8);
		}
	}

	public DateTime LastUpdated
	{
		get
		{
			ResolveSchemaRowset();
			return m_mpInternalMetadataObject.GetPropertyTime(6);
		}
	}

	public string Caption
	{
		get
		{
			ResolveSchemaRowset();
			return m_mpInternalMetadataObject.GetPropertyString(15);
		}
	}

	public string Description
	{
		get
		{
			ResolveSchemaRowset();
			return m_mpInternalMetadataObject.GetPropertyString(10);
		}
	}

	public sealed override string UniqueName => Name;

	public sealed override string Name
	{
		get
		{
			string mpCubeName = m_mpCubeName;
			if (mpCubeName != null)
			{
				return mpCubeName;
			}
			return m_mpInternalMetadataObject.GetPropertyString(2);
		}
	}

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	private void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			InternalMetadataObject mpInternalMetadataObject = m_mpInternalMetadataObject;
			if (null != mpInternalMetadataObject)
			{
				mpInternalMetadataObject.Dispose(fDestruction: false);
				m_mpInternalMetadataObject = null;
			}
			m_mpDimensionCollection = null;
			m_mpKpiCollection = null;
			m_mpMeasureCollection = null;
			GC.SuppressFinalize(this);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public unsafe object GetSchemaObject(SchemaObjectType schemaObjectType, string uniqueName)
	{
		ResolveSchemaRowset();
		if (null == uniqueName)
		{
			throw new ArgumentOutOfRangeException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0L_0040JOKMPCCK_0040uniqueName_003F_0024AA_0040)));
		}
		object itemByUniqueName;
		if (SchemaObjectType.ObjectTypeDimension == schemaObjectType)
		{
			itemByUniqueName = Dimensions.m_mpInternalCollection.GetItemByUniqueName(uniqueName);
		}
		else if (SchemaObjectType.ObjectTypeKpi == schemaObjectType)
		{
			itemByUniqueName = Kpis.m_mpInternalCollection.GetItemByUniqueName(uniqueName);
		}
		else if (SchemaObjectType.ObjectTypeMeasure == schemaObjectType)
		{
			itemByUniqueName = Measures.m_mpInternalCollection.GetItemByUniqueName(uniqueName);
		}
		else if (SchemaObjectType.ObjectTypeNamedSet == schemaObjectType)
		{
			itemByUniqueName = NamedSets.m_mpInternalCollection.GetItemByUniqueName(uniqueName);
		}
		else if (SchemaObjectType.ObjectTypeHierarchy == schemaObjectType)
		{
			itemByUniqueName = new HierarchyCollection(this, uniqueName).m_mpInternalCollection.GetItemByUniqueName(uniqueName);
		}
		else
		{
			if (SchemaObjectType.ObjectTypeLevel != schemaObjectType)
			{
				throw new ArgumentOutOfRangeException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BB_0040BCIAKECG_0040schemaObjectType_003F_0024AA_0040)));
			}
			itemByUniqueName = new LevelCollection(this, uniqueName).m_mpInternalCollection.GetItemByUniqueName(uniqueName);
		}
		if (null == itemByUniqueName)
		{
			AdomdException ex = new AdomdException(-1053884412);
			ex.AddLastErrorNote(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0L_0040FPGNNNCO_0040uniquename_003F_0024AA_0040)), uniqueName);
			throw ex;
		}
		return itemByUniqueName;
	}

	internal CubeDef(string in_mpCubeName)
	{
		if (in_mpCubeName == null)
		{
			throw new ArgumentException();
		}
		m_mpCubeName = in_mpCubeName;
	}

	internal unsafe CubeDef(PCDiscoverRowset* in_pDiscRowset)
	{
		if (in_pDiscRowset == null)
		{
			throw new ArgumentException();
		}
		(m_mpInternalMetadataObject = new InternalMetadataObject()).PopulateProperties(in_pDiscRowset);
	}

	private void Swap(CubeDef mpOtherCube)
	{
		string mpCubeName = mpOtherCube.m_mpCubeName;
		mpOtherCube.m_mpCubeName = m_mpCubeName;
		m_mpCubeName = mpCubeName;
		InternalMetadataObject mpInternalMetadataObject = mpOtherCube.m_mpInternalMetadataObject;
		mpOtherCube.m_mpInternalMetadataObject = m_mpInternalMetadataObject;
		m_mpInternalMetadataObject = mpInternalMetadataObject;
		DimensionCollection mpDimensionCollection = mpOtherCube.m_mpDimensionCollection;
		mpOtherCube.m_mpDimensionCollection = m_mpDimensionCollection;
		m_mpDimensionCollection = mpDimensionCollection;
		KpiCollection mpKpiCollection = mpOtherCube.m_mpKpiCollection;
		mpOtherCube.m_mpKpiCollection = m_mpKpiCollection;
		m_mpKpiCollection = mpKpiCollection;
		MeasureCollection mpMeasureCollection = mpOtherCube.m_mpMeasureCollection;
		mpOtherCube.m_mpMeasureCollection = m_mpMeasureCollection;
		m_mpMeasureCollection = mpMeasureCollection;
		NamedSetCollection mpNamedSetCollection = mpOtherCube.m_mpNamedSetCollection;
		mpOtherCube.m_mpNamedSetCollection = m_mpNamedSetCollection;
		m_mpNamedSetCollection = mpNamedSetCollection;
	}

	private void ResolveSchemaRowset()
	{
		string mpCubeName = m_mpCubeName;
		if (mpCubeName != null)
		{
			CubeDef mpOtherCube = new CubeCollection(mpCubeName).m_mpInternalCollection.GetItem(0) as CubeDef;
			Swap(mpOtherCube);
		}
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
