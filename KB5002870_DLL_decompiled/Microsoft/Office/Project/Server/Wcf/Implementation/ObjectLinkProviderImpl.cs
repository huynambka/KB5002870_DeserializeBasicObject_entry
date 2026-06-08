using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "ObjectLinkProvider")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ObjectLinkProvider/", Name = "ObjectLinkProvider", Description = "Contains the ObjectLinkProvider web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class ObjectLinkProviderImpl : BusinessObjectWrapperBase, IObjectLinkProvider
{
	internal ObjectLinkProviderImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "ObjectLinkProvider", errorConversionDelegate)
	{
	}

	internal ObjectLinkProviderImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "ObjectLinkProvider", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public ObjectLinkProviderDataSet ReadLinkedWebObjects(Guid objectUid, int filterWebObjectTypes)
	{
		ObjectLinkProviderDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLinkedWebObjects", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadLinkedWebObjects(objectUid, filterWebObjectTypes);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ObjectLinkProviderDataSet ReadProjectLinkedWebObjects(Guid projectUid, int filterWebObjectTypes, bool includeTaskLinkedObjects)
	{
		ObjectLinkProviderDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectLinkedWebObjects", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadProjectLinkedWebObjects(projectUid, filterWebObjectTypes, includeTaskLinkedObjects);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ObjectLinkProviderDataSet ReadTaskLinkedWebObjects(Guid taskUid, int filterWebObjectTypes)
	{
		ObjectLinkProviderDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTaskLinkedWebObjects", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadTaskLinkedWebObjects(taskUid, filterWebObjectTypes);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ObjectLinkProviderDataSet ReadSharePointItemLinkedWebObjects(int tpId, Guid sharePointListName, int filterWebObjectTypes)
	{
		ObjectLinkProviderDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadSharePointItemLinkedWebObjects", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadSharePointItemLinkedWebObjects(tpId, sharePointListName, filterWebObjectTypes);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ObjectLinkProviderDataSet ReadWebObject(Guid webObjectUid)
	{
		ObjectLinkProviderDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWebObject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadWebObject(webObjectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ObjectLinkProviderDataSet ReadProjectWebObject(Guid projectUid, bool includeTaskObjects)
	{
		ObjectLinkProviderDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectWebObject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadProjectWebObject(projectUid, includeTaskObjects);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ObjectLinkProviderDataSet ReadTaskWebObject(Guid taskUid)
	{
		ObjectLinkProviderDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTaskWebObject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadTaskWebObject(taskUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ObjectLinkProviderDataSet ReadSharePointWebObject(int tpId, Guid sharePointListName)
	{
		ObjectLinkProviderDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadSharePointWebObject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadSharePointWebObject(tpId, sharePointListName);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ObjectLinkProviderDataSet ReadObjectByDescription(string description)
	{
		ObjectLinkProviderDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadObjectByDescription", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadObjectByDescription(description);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int CreateWebObjectLinksByGuid(Guid webObjectUid, Guid[] webObjectUidsToLinkTo, WebObjectLinkType[] linkTypes)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("CreateWebObjectLinksByGuid", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.CreateWebObjectLinksByGuid(webObjectUid, webObjectUidsToLinkTo, linkTypes);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int CreateWebObjectLinks(ObjectLinkProviderDataSet primaryDataSet, ObjectLinkProviderDataSet linkDataSet, WebObjectLinkType[] linkTypes)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("CreateWebObjectLinks", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.CreateWebObjectLinks(primaryDataSet, linkDataSet, linkTypes);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ReadOrCreateWebObjects(ref ObjectLinkProviderDataSet lookupDataSet)
	{
		ObjectLinkProviderDataSet lookupDataSet_ = lookupDataSet;
		base.Invoker.InvokeBusinessObjectMethod("ReadOrCreateWebObjects", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				objectLinkProvider.ReadOrCreateWebObjects(ref lookupDataSet_);
			}
		});
		lookupDataSet = lookupDataSet_;
	}

	[OperationBehavior]
	[WebMethod]
	public int DeleteWebObjectLink(Guid webObjectUid1, Guid webObjectUid2)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("DeleteWebObjectLink", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.DeleteWebObjectLink(webObjectUid1, webObjectUid2);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteProjectWebObjects(Guid projectUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteProjectWebObjects", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				objectLinkProvider.DeleteProjectWebObjects(projectUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteWebObject(Guid webObjectUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteWebObject", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				objectLinkProvider.DeleteWebObject(webObjectUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public WebObjectLinkType ReadObjectLinkType(Guid object1, Guid object2)
	{
		WebObjectLinkType retval = WebObjectLinkType.NoLink;
		base.Invoker.InvokeBusinessObjectMethod("ReadObjectLinkType", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadObjectLinkType(object1, object2);
			}
		});
		return retval;
	}
}
