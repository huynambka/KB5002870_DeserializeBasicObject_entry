using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "d7235d2f-6f0b-4e9d-a7e3-292e59507386", ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(StagePDPObjectFactory), SampleUrl = "{apiroot}/ProjectServer/Stages('{stageid}')/ProjectDetailPages('{pageid}')")]
public class StageDetailPage : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Stages('{stageid}')/ProjectDetailPages('{pageid}')";

	private Lazy<Uri> _urlPath;

	internal StageDetailPageCollection Collection { get; set; }

	internal WorkflowDataSet.WorkflowStagePDPsRow DataSetRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(Collection.Stage.ObjectId, base.ClientId);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public Stage Stage => Collection.Stage;

	[ClientCallableProperty]
	public ProjectDetailPage Page
	{
		get
		{
			return ProjectDetailPageCollection.Instance.GetByGuid(base.ClientId);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			DataSetRow.PDP_UID = value.ClientId;
			DataSetRow.PDP_NAME = value.Name;
			DataSetRow.PDP_ID = ((SPItem)value.Item).ID;
		}
	}

	[ClientCallableProperty]
	public int Position
	{
		get
		{
			return DataSetRow.PDP_POSITION;
		}
		set
		{
			DataSetRow.PDP_POSITION = value;
		}
	}

	[ClientCallableProperty]
	public string Description
	{
		get
		{
			return DataSetRow.GetValue<string>("PDP_STAGE_DESCRIPTION");
		}
		set
		{
			DataSetRow.PDP_STAGE_DESCRIPTION = value;
		}
	}

	[ClientCallableProperty]
	public bool RequiresAttention
	{
		get
		{
			return DataSetRow.PDP_REQUIRES_ATTENTION;
		}
		set
		{
			DataSetRow.PDP_REQUIRES_ATTENTION = value;
		}
	}

	internal StageDetailPage(StageDetailPageCollection collection, WorkflowDataSet.WorkflowStagePDPsRow dataSetRow)
	{
		base.ClientId = dataSetRow.PDP_UID;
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
