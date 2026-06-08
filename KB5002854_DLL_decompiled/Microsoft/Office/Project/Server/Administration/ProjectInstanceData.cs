using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

internal class ProjectInstanceData
{
	private bool _isDirty;

	private bool _isUpdating;

	private bool _isReadOnlyMode;

	private bool _isOverQuota;

	private bool _isDeleted;

	private bool _isSuspendedLicense;

	private int _lcid;

	private ProjectProvisionResultsType _provisioningResult;

	private static Type _instanceDataUtilType;

	public bool IsUpdating
	{
		get
		{
			return _isUpdating;
		}
		set
		{
			if (_isUpdating != value)
			{
				_isUpdating = value;
				_isDirty = true;
			}
		}
	}

	public bool IsReadOnlyMode
	{
		get
		{
			return _isReadOnlyMode;
		}
		set
		{
			if (_isReadOnlyMode != value)
			{
				_isReadOnlyMode = value;
				_isDirty = true;
			}
		}
	}

	public bool IsOverQuota
	{
		get
		{
			return _isOverQuota;
		}
		set
		{
			if (_isOverQuota != value)
			{
				_isOverQuota = value;
				_isDirty = true;
			}
		}
	}

	public bool IsSuspendedLicense
	{
		get
		{
			return _isSuspendedLicense;
		}
		set
		{
			if (_isSuspendedLicense != value)
			{
				_isSuspendedLicense = value;
				_isDirty = true;
			}
		}
	}

	public bool IsDeleted
	{
		get
		{
			return _isDeleted;
		}
		set
		{
			if (_isDeleted != value)
			{
				_isDeleted = value;
				_isDirty = true;
			}
		}
	}

	public int Lcid
	{
		get
		{
			return _lcid;
		}
		set
		{
			if (_lcid != value)
			{
				_lcid = value;
				_isDirty = true;
			}
		}
	}

	public ProjectProvisionResultsType ProvisioningResult
	{
		get
		{
			return _provisioningResult;
		}
		set
		{
			if (_provisioningResult != value)
			{
				_provisioningResult = value;
				_isDirty = true;
			}
		}
	}

	public bool IsDirty => _isDirty;

	public ProjectInstanceData()
	{
	}

	public ProjectInstanceData(bool isUpdating, bool isReadOnlyMode, bool isOverQuota, bool isDeleted, int lcid, ProjectProvisionResultsType provisioningResult)
	{
		_isUpdating = isUpdating;
		_isReadOnlyMode = isReadOnlyMode;
		_isOverQuota = isOverQuota;
		_isDeleted = isDeleted;
		_lcid = lcid;
		_provisioningResult = provisioningResult;
		_isDirty = false;
	}

	public ProjectInstanceData(bool isUpdating, bool isReadOnlyMode, bool isOverQuota, bool isDeleted, bool isSuspendedLicense, int lcid, ProjectProvisionResultsType provisioningResult)
	{
		_isUpdating = isUpdating;
		_isReadOnlyMode = isReadOnlyMode;
		_isOverQuota = isOverQuota;
		_isDeleted = isDeleted;
		_isSuspendedLicense = isSuspendedLicense;
		_lcid = lcid;
		_provisioningResult = provisioningResult;
		_isDirty = false;
	}

	internal static bool ShouldUseSuspendedLicenseFeature()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ShouldUseSuspendedLicenseFeature");
		try
		{
			return (bool)ExecuteProjectInstanceDataUtilMethod("ShouldUseSuspendedLicenseFeature");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void ApplyChangesToContentDatabase(Guid siteId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (!_isDirty)
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("ProjectInstanceData:ApplyChangesToContentDatabase_CreatingContext");
		try
		{
			using IDisposable context = PsiServiceApplication.GetPlatformContext(siteId);
			ApplyChangesToContentDatabase(context);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void ApplyChangesToContentDatabase(IDisposable context)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (!_isDirty)
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("ProjectInstanceData:ApplyChangesToContentDatabase_WithContext");
		try
		{
			ExecuteProjectInstanceDataUtilMethod("WriteProjectInstanceData", context, this);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static ProjectInstanceData GetFromContentDatabase(Guid siteId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ProjectInstanceData:GetFromDatabase_CreatingContext");
		try
		{
			using IDisposable context = PsiServiceApplication.GetPlatformContext(siteId);
			return GetFromContentDatabase(context, siteId);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static ProjectInstanceData GetFromContentDatabase(IDisposable context, Guid siteId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ProjectInstanceData:GetFromContentDatabase_WithContext");
		try
		{
			return ExecuteProjectInstanceDataUtilMethod("ReadProjectInstanceData", context) as ProjectInstanceData;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static object ExecuteProjectInstanceDataUtilMethod(string methodName, params object[] list)
	{
		object result = null;
		if (_instanceDataUtilType == null)
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			_instanceDataUtilType = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.ProjectInstanceDataUtil");
		}
		if (_instanceDataUtilType != null)
		{
			try
			{
				result = _instanceDataUtilType.InvokeMember(methodName, BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, list, CultureInfo.InvariantCulture);
			}
			catch (TargetInvocationException ex)
			{
				if (ex.InnerException != null)
				{
					throw ex.InnerException;
				}
				throw;
			}
		}
		else
		{
			ULS.SendTraceTag(6381699u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "Failed to get ProjectInstanceDataUtil Type for running method {0}", methodName);
		}
		return result;
	}
}
