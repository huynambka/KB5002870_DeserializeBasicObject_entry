using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Query;

public sealed class SchemaInfoGetter : IDisposable
{
	private unsafe IColumnMapper* m_pColMapper;

	private unsafe IApplicationSchema* m_pAppSchema;

	private bool m_fDisposed = false;

	public unsafe SchemaInfoGetter(IColumnMapper* pColMapper, IApplicationSchema* pAppSchema)
	{
		if (pColMapper == null)
		{
			throw new ArgumentNullException("pColMapper");
		}
		if (pAppSchema == null)
		{
			throw new ArgumentNullException("pAppSchema");
		}
		m_pColMapper = pColMapper;
		m_pAppSchema = pAppSchema;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool GetPropertyInformation(string strPropName, out DbPropertyInformation propertyInformation)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out tagDBID tagDBID);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort eDBType);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out uint eFlags);
		if (global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EGetSchemaInfo(strPropName, &tagDBID, &eDBType, &eFlags, m_pColMapper, m_pAppSchema) == 0)
		{
			return false;
		}
		propertyInformation.m_pid = System.Runtime.CompilerServices.Unsafe.As<tagDBID, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tagDBID, 24));
		propertyInformation.m_eDBType = eDBType;
		propertyInformation.m_eFlags = eFlags;
		return true;
	}

	private void _0021SchemaInfoGetter()
	{
		DisposeObject(fDisposing: false);
	}

	private void _007ESchemaInfoGetter()
	{
		DisposeObject(fDisposing: true);
	}

	private unsafe void DisposeObject([MarshalAs(UnmanagedType.U1)] bool fDisposing)
	{
		//IL_0010: Expected I, but got I8
		//IL_0018: Expected I, but got I8
		if (!m_fDisposed)
		{
			m_pColMapper = null;
			m_pAppSchema = null;
			m_fDisposed = true;
			if (fDisposing)
			{
				GC.SuppressFinalize(this);
			}
		}
	}

	[HandleProcessCorruptedStateExceptions]
	protected void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			DisposeObject(fDisposing: true);
			return;
		}
		try
		{
			DisposeObject(fDisposing: false);
		}
		finally
		{
			base.Finalize();
		}
	}

	public sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	~SchemaInfoGetter()
	{
		Dispose(A_0: false);
	}
}
