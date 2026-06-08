using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("ObjectLinkProvider")]
public interface IObjectLinkProvider
{
	[PSIWebMethod("ReadLinkedWebObjects", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ObjectLinkProviderDataSet ReadLinkedWebObjects(Guid objectUid, int filterWebObjectTypes);

	[PSIWebMethod("ReadProjectLinkedWebObjects", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ObjectLinkProviderDataSet ReadProjectLinkedWebObjects(Guid projectUid, int filterWebObjectTypes, bool includeTaskLinkedObjects);

	[PSIWebMethod("ReadTaskLinkedWebObjects", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ObjectLinkProviderDataSet ReadTaskLinkedWebObjects(Guid taskUid, int filterWebObjectTypes);

	[PSIWebMethod("ReadSharePointItemLinkedWebObjects", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ObjectLinkProviderDataSet ReadSharePointItemLinkedWebObjects(int tpId, Guid sharePointListName, int filterWebObjectTypes);

	[PSIWebMethod("ReadWebObject", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ObjectLinkProviderDataSet ReadWebObject(Guid webObjectUid);

	[PSIWebMethod("ReadProjectWebObject", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ObjectLinkProviderDataSet ReadProjectWebObject(Guid projectUid, bool includeTaskObjects);

	[PSIWebMethod("ReadTaskWebObject", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ObjectLinkProviderDataSet ReadTaskWebObject(Guid taskUid);

	[PSIWebMethod("ReadSharePointWebObject", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ObjectLinkProviderDataSet ReadSharePointWebObject(int tpId, Guid sharePointListName);

	[PSIWebMethod("ReadObjectByDescription retrieves the object in the web objects table with the supplied description.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ObjectLinkProviderDataSet ReadObjectByDescription(string description);

	[PSIWebMethod("CreateWebObjectLinksByGuid", "CustomPermissions")]
	int CreateWebObjectLinksByGuid(Guid webObjectUid, Guid[] webObjectUidsToLinkTo, WebObjectLinkType[] linkTypes);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("CreateWebObjectLinks", "CustomPermissions")]
	int CreateWebObjectLinks(ObjectLinkProviderDataSet primaryDataSet, ObjectLinkProviderDataSet linkDataSet, WebObjectLinkType[] linkTypes);

	[PSIWebMethod("ReadOrCreateWebObjects reads or creates web objects corresponding to each WebObjectRow in the lookupDataSet. Each WebObjectRow is supplied with a guid and enough data to either look up or create a web object corresponding to the data in the data row. A WOBJ_UID must always be supplied with this method. If a web object is found that matches the WOBJ_UID that is supplied, then the data for that object is filled in. If a matching object is found using the extended data, then the passed WOBJ_UID is replaced with the actual WOBJ_UID of the web object in the database. If an object does not exist that matches either the WOBJ_UID or other supplied data, then a record is inserted, using the WOBJ_UID supplied in the data row.", "CustomPermissions")]
	void ReadOrCreateWebObjects(ref ObjectLinkProviderDataSet lookupDataSet);

	[PSIWebMethod("DeleteWebObjectLink deletes the link between two web objects", "CustomPermissions")]
	int DeleteWebObjectLink(Guid webObjectUid1, Guid webObjectUid2);

	[PSIWebMethod("DeleteProjectWebObjects deletes all of the web objects that belong to a specified project as well as the links to those objects.", "CustomPermissions")]
	void DeleteProjectWebObjects(Guid projectUid);

	[PSIWebMethod("DeleteWebObject deletes not only the web object, but also severs any links to other web objects.", "CustomPermissions")]
	void DeleteWebObject(Guid webObjectUid);

	[PSIWebMethod("ReadObjectLinkType", "CustomPermissions", IsReadOnlySafeMethod = true)]
	WebObjectLinkType ReadObjectLinkType(Guid object1, Guid object2);
}
