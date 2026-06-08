using System;
using System.Globalization;
using System.Security.Principal;
using System.Threading;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.InProc;

public class CustomFields : BusinessObjectWrapperBase, IDisposable
{
	public CustomFields(string siteUrl)
		: base(siteUrl)
	{
	}

	public CustomFields(string siteUrl, IIdentity explicitIdentity)
		: base(siteUrl, explicitIdentity)
	{
	}

	public CustomFields(IPSContextInfoInternal contextInfo)
		: base(contextInfo)
	{
	}

	public void Dispose()
	{
		Dispose(bDisposing: true);
		GC.SuppressFinalize(this);
	}

	public virtual void CheckOutCustomFields(Guid[] array)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "CheckOutCustomFields", false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				customFields.CheckOutCustomFields(array);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.CheckOutCustomFields");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedCheckOutCustomFields(Guid[] array)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			CheckOutCustomFields(array);
		});
	}

	public virtual void CheckInCustomFields(Guid[] array, bool force)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null)
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				customFields.CheckInCustomFields(array, force);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.CheckInCustomFields");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedCheckInCustomFields(Guid[] array, bool force)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			CheckInCustomFields(array, force);
		});
	}

	public virtual CustomFieldDataSet ReadCustomFields(string xmlFilter, bool autoCheckOut)
	{
		CustomFieldDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadCustomFields", false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject))
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				result = customFields.ReadCustomFields(xmlFilter, autoCheckOut);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.ReadCustomFields");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual CustomFieldDataSet ElevatedReadCustomFields(string xmlFilter, bool autoCheckOut)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		CustomFieldDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadCustomFields(xmlFilter, autoCheckOut);
		});
		return retval;
	}

	public virtual CustomFieldDataSet ReadCustomFieldsByMdPropUids(Guid[] md_prop_uids, bool autoCheckOut)
	{
		CustomFieldDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadCustomFieldsByMdPropUids", false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ViewResourcePlan, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject, PSSecurityGlobalPermission.ManagePrioritizations, PSSecurityGlobalPermission.ManagePortfolioAnalyses, PSSecurityGlobalPermission.ManageCubeBuildingService))
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				result = customFields.ReadCustomFieldsByMdPropUids(md_prop_uids, autoCheckOut);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.ReadCustomFieldsByMdPropUids");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual CustomFieldDataSet ElevatedReadCustomFieldsByMdPropUids(Guid[] md_prop_uids, bool autoCheckOut)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		CustomFieldDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadCustomFieldsByMdPropUids(md_prop_uids, autoCheckOut);
		});
		return retval;
	}

	public virtual CustomFieldDataSet ReadCustomFieldsByEntity(Guid entityUid)
	{
		CustomFieldDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadCustomFieldsByEntity", false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject, PSSecurityGlobalPermission.ManageWorkflow))
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				result = customFields.ReadCustomFieldsByEntity(entityUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.ReadCustomFieldsByEntity");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual CustomFieldDataSet ElevatedReadCustomFieldsByEntity(Guid entityUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		CustomFieldDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadCustomFieldsByEntity(entityUid);
		});
		return retval;
	}

	public virtual void CreateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "CreateCustomFields", false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				customFields.CreateCustomFields(cfds, validateOnly, autoCheckIn);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.CreateCustomFields");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedCreateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			CreateCustomFields(cfds, validateOnly, autoCheckIn);
		});
	}

	public virtual void UpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "UpdateCustomFields", false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				customFields.UpdateCustomFields(cfds, validateOnly, autoCheckIn);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.UpdateCustomFields");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedUpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			UpdateCustomFields(cfds, validateOnly, autoCheckIn);
		});
	}

	public virtual void DeleteCustomFields(Guid[] CustomFieldIDs)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "DeleteCustomFields", false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				customFields.DeleteCustomFields(CustomFieldIDs);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.DeleteCustomFields");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedDeleteCustomFields(Guid[] CustomFieldIDs)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			DeleteCustomFields(CustomFieldIDs);
		});
	}

	public virtual void CreateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "CreateCustomFields2", false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				customFields.CreateCustomFields2(cfds, validateOnly, autoCheckIn);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.CreateCustomFields2");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedCreateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			CreateCustomFields2(cfds, validateOnly, autoCheckIn);
		});
	}

	public virtual void UpdateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "UpdateCustomFields2", false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				customFields.UpdateCustomFields2(cfds, validateOnly, autoCheckIn);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.UpdateCustomFields2");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedUpdateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			UpdateCustomFields2(cfds, validateOnly, autoCheckIn);
		});
	}

	public virtual CustomFieldDataSet ReadCustomFields2(string xmlFilter, bool autoCheckOut)
	{
		CustomFieldDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadCustomFields2", false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject))
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				result = customFields.ReadCustomFields2(xmlFilter, autoCheckOut);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.ReadCustomFields2");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual CustomFieldDataSet ElevatedReadCustomFields2(string xmlFilter, bool autoCheckOut)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		CustomFieldDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadCustomFields2(xmlFilter, autoCheckOut);
		});
		return retval;
	}

	public virtual CustomFieldDataSet ReadCustomFieldsByMdPropUids2(Guid[] md_prop_uids, bool autoCheckOut)
	{
		CustomFieldDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadCustomFieldsByMdPropUids2", false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ViewResourcePlan, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				result = customFields.ReadCustomFieldsByMdPropUids2(md_prop_uids, autoCheckOut);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.ReadCustomFieldsByMdPropUids2");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual CustomFieldDataSet ElevatedReadCustomFieldsByMdPropUids2(Guid[] md_prop_uids, bool autoCheckOut)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		CustomFieldDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadCustomFieldsByMdPropUids2(md_prop_uids, autoCheckOut);
		});
		return retval;
	}

	public virtual CustomFieldDataSet ReadCustomFieldsByEntity2(Guid entityUid)
	{
		CustomFieldDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.CustomFields customFields = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadCustomFieldsByEntity2", false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject, PSSecurityGlobalPermission.ManagePortfolioAnalyses, PSSecurityGlobalPermission.ManageWorkflow))
			{
				customFields = new Microsoft.Office.Project.Server.BusinessLayer.CustomFields(platformContext);
				result = customFields.ReadCustomFieldsByEntity2(entityUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.CustomFields.ReadCustomFieldsByEntity2");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual CustomFieldDataSet ElevatedReadCustomFieldsByEntity2(Guid entityUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		CustomFieldDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadCustomFieldsByEntity2(entityUid);
		});
		return retval;
	}
}
