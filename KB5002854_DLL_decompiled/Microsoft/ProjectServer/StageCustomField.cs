using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "c2b6a35d-b90b-4396-bb02-db8e34966013", ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(StageCustomFieldObjectFactory), SampleUrl = "{apiroot}/ProjectServer/Stages('{stageid}')/CustomFields('{fieldid}')")]
public class StageCustomField : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Stages('{stageid}')/CustomFields('{fieldid}')";

	private Lazy<Uri> _urlPath;

	internal StageCustomFieldCollection Collection { get; set; }

	internal WorkflowDataSet.WorkflowStageCustomFieldsRow DataSetRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(Collection.Stage.ObjectId, base.ClientId);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public Stage Stage => Collection.Stage;

	[ClientCallableProperty]
	public string Name => DataSetRow.MD_PROP_NAME;

	[ClientCallableProperty]
	public bool ReadOnly => DataSetRow.READ_ONLY;

	[ClientCallableProperty]
	public bool Required => DataSetRow.REQUIRED;

	internal StageCustomField(StageCustomFieldCollection collection, WorkflowDataSet.WorkflowStageCustomFieldsRow dataSetRow)
	{
		base.ClientId = dataSetRow.MD_PROP_UID;
		Collection = collection;
		DataSetRow = dataSetRow;
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { Collection.UrlPath, base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify stages.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		Collection.Remove(this);
	}
}
