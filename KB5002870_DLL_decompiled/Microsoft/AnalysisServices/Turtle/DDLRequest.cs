using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public class DDLRequest
{
	internal DDLType ddlType;

	internal ObjectType objectType;

	internal XElement xml;

	internal DDLRequest(DDLType ddlType, ObjectType objectType)
		: this(ddlType, objectType, null)
	{
	}

	internal DDLRequest(DDLType ddlType, ObjectType objectType, XElement xml)
	{
		this.ddlType = ddlType;
		this.objectType = objectType;
		this.xml = xml;
	}

	internal static DDLRequest DeletionRequest(MetadataObject obj)
	{
		DDLRequest dDLRequest = new DDLRequest(DDLType.Delete, obj.ObjectType);
		dDLRequest.xml = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(dDLRequest.xml, obj, DDLType.Delete);
		return dDLRequest;
	}

	internal static DDLRequest ModelDeletionRequest()
	{
		DDLRequest dDLRequest = new DDLRequest(DDLType.Delete, ObjectType.Model);
		dDLRequest.xml = DDLUtil.CreateRowElement();
		return dDLRequest;
	}
}
