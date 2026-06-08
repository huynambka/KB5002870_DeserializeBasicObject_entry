using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class Dimension : IDisposable, IMetadataObject
{
	private InternalMetadataObject m_mpInternalMetadataObject;

	private CubeDef m_mpParentCube;

	private HierarchyCollection m_mpAttributeHierarchies;

	private HierarchyCollection m_mpHierarchies;

	public PropertyCollection Properties => m_mpInternalMetadataObject.GetProperties();

	public HierarchyCollection AttributeHierarchies
	{
		get
		{
			if (null == m_mpAttributeHierarchies)
			{
				m_mpAttributeHierarchies = new HierarchyCollection(this, fIsAttrHier: true);
			}
			return m_mpAttributeHierarchies;
		}
	}

	public HierarchyCollection Hierarchies
	{
		get
		{
			if (null == m_mpHierarchies)
			{
				m_mpHierarchies = new HierarchyCollection(this, fIsAttrHier: false);
			}
			return m_mpHierarchies;
		}
	}

	public DimensionTypeEnum DimensionType => m_mpInternalMetadataObject.GetPropertyInt(8) switch
	{
		0 => DimensionTypeEnum.Unknown, 
		1 => DimensionTypeEnum.Time, 
		2 => DimensionTypeEnum.Measure, 
		3 => DimensionTypeEnum.Other, 
		5 => DimensionTypeEnum.Quantitative, 
		6 => DimensionTypeEnum.Accounts, 
		7 => DimensionTypeEnum.Customers, 
		8 => DimensionTypeEnum.Products, 
		9 => DimensionTypeEnum.Scenario, 
		10 => DimensionTypeEnum.Utility, 
		11 => DimensionTypeEnum.Currency, 
		12 => DimensionTypeEnum.Rates, 
		13 => DimensionTypeEnum.Channel, 
		14 => DimensionTypeEnum.Promotion, 
		15 => DimensionTypeEnum.Organization, 
		16 => DimensionTypeEnum.BillOfMaterials, 
		17 => DimensionTypeEnum.Geography, 
		_ => DimensionTypeEnum.Other, 
	};

	public bool WriteEnabled
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_mpInternalMetadataObject.GetPropertyBool(13);
		}
	}

	public CubeDef ParentCube => m_mpParentCube;

	public string Caption => m_mpInternalMetadataObject.GetPropertyString(6);

	public string Description => m_mpInternalMetadataObject.GetPropertyString(11);

	public sealed override string UniqueName => m_mpInternalMetadataObject.GetPropertyString(4);

	public sealed override string Name => m_mpInternalMetadataObject.GetPropertyString(3);

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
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
			m_mpAttributeHierarchies = null;
			m_mpHierarchies = null;
			m_mpParentCube = null;
			GC.SuppressFinalize(this);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal unsafe Dimension(CubeDef parentCube, PCDiscoverRowset* in_pDiscRowset)
	{
		if (parentCube != null && in_pDiscRowset != null)
		{
			(m_mpInternalMetadataObject = new InternalMetadataObject()).PopulateProperties(in_pDiscRowset);
			m_mpParentCube = parentCube;
			return;
		}
		throw new ArgumentException();
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
