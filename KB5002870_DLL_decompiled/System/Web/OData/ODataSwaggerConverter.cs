using System.Linq;
using System.Web.Http;
using Microsoft.OData.Edm;
using Newtonsoft.Json.Linq;

namespace System.Web.OData;

public class ODataSwaggerConverter
{
	private const string DefaultHost = "default";

	private const string DefaultbasePath = "/odata";

	private static readonly Uri DefaultMetadataUri = new Uri("http://localhost");

	public Uri MetadataUri { get; set; }

	public string Host { get; set; }

	public string BasePath { get; set; }

	public IEdmModel EdmModel { get; private set; }

	public virtual Version SwaggerVersion => new Version(2, 0);

	protected virtual JObject SwaggerDocument { get; set; }

	protected virtual JObject SwaggerPaths { get; set; }

	protected virtual JObject SwaggerTypeDefinitions { get; set; }

	public ODataSwaggerConverter(IEdmModel model)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		EdmModel = model;
		MetadataUri = DefaultMetadataUri;
		Host = "default";
		BasePath = "/odata";
	}

	public virtual JObject GetSwaggerModel()
	{
		if (SwaggerDocument != null)
		{
			return SwaggerDocument;
		}
		InitializeStart();
		InitializeDocument();
		InitializeContainer();
		InitializeTypeDefinitions();
		InitializeOperations();
		InitializeEnd();
		return SwaggerDocument;
	}

	protected virtual void InitializeStart()
	{
		SwaggerDocument = null;
		SwaggerPaths = null;
		SwaggerTypeDefinitions = null;
	}

	protected virtual void InitializeDocument()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		JObject val = new JObject();
		val.Add("swagger", JToken.op_Implicit(SwaggerVersion.ToString()));
		JObject val2 = new JObject();
		val2.Add("title", JToken.op_Implicit("OData Service"));
		val2.Add("description", JToken.op_Implicit("The OData Service at " + MetadataUri));
		val2.Add("version", JToken.op_Implicit("0.1.0"));
		val2.Add("x-odata-version", JToken.op_Implicit("4.0"));
		val.Add("info", (JToken)(object)val2);
		val.Add("host", JToken.op_Implicit(Host));
		val.Add("schemes", (JToken)new JArray((object)"http"));
		val.Add("basePath", JToken.op_Implicit(BasePath));
		val.Add("consumes", (JToken)new JArray((object)"application/json"));
		val.Add("produces", (JToken)new JArray((object)"application/json"));
		SwaggerDocument = val;
	}

	protected virtual void InitializeContainer()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SwaggerPaths = new JObject();
		SwaggerDocument.Add("paths", (JToken)(object)SwaggerPaths);
		if (EdmModel.EntityContainer == null)
		{
			return;
		}
		foreach (IEdmEntitySet item in ExtensionMethods.EntitySets(EdmModel.EntityContainer))
		{
			SwaggerPaths.Add("/" + ((IEdmNamedElement)item).Name, (JToken)(object)ODataSwaggerUtilities.CreateSwaggerPathForEntitySet((IEdmNavigationSource)(object)item));
			SwaggerPaths.Add(ODataSwaggerUtilities.GetPathForEntity((IEdmNavigationSource)(object)item), (JToken)(object)ODataSwaggerUtilities.CreateSwaggerPathForEntity((IEdmNavigationSource)(object)item));
		}
		foreach (IEdmOperationImport item2 in ExtensionMethods.OperationImports(EdmModel.EntityContainer))
		{
			SwaggerPaths.Add(ODataSwaggerUtilities.GetPathForOperationImport(item2), (JToken)(object)ODataSwaggerUtilities.CreateSwaggerPathForOperationImport(item2));
		}
	}

	protected virtual void InitializeTypeDefinitions()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SwaggerTypeDefinitions = new JObject();
		SwaggerDocument.Add("definitions", (JToken)(object)SwaggerTypeDefinitions);
		foreach (IEdmStructuredType item in EdmModel.SchemaElements.OfType<IEdmStructuredType>())
		{
			SwaggerTypeDefinitions.Add(ExtensionMethods.FullTypeName((IEdmType)(object)item), (JToken)(object)ODataSwaggerUtilities.CreateSwaggerTypeDefinitionForStructuredType(item));
		}
	}

	protected virtual void InitializeOperations()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Invalid comparison between Unknown and I4
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		if (EdmModel.EntityContainer == null)
		{
			return;
		}
		foreach (IEdmOperation item in EdmModel.SchemaElements.OfType<IEdmOperation>())
		{
			if (!item.IsBound)
			{
				continue;
			}
			IEdmOperationParameter val = item.Parameters.First();
			IEdmType definition = val.Type.Definition;
			if ((int)definition.TypeKind == 2)
			{
				IEdmEntityType entityType = (IEdmEntityType)definition;
				foreach (IEdmEntitySet item2 in from es in ExtensionMethods.EntitySets(EdmModel.EntityContainer)
					where ((object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)es)).Equals((object)entityType)
					select es)
				{
					SwaggerPaths.Add(ODataSwaggerUtilities.GetPathForOperationOfEntity(item, (IEdmNavigationSource)(object)item2), (JToken)(object)ODataSwaggerUtilities.CreateSwaggerPathForOperationOfEntity(item, (IEdmNavigationSource)(object)item2));
				}
			}
			else
			{
				if ((int)definition.TypeKind != 4)
				{
					continue;
				}
				IEdmCollectionType val2 = (IEdmCollectionType)(object)((definition is IEdmCollectionType) ? definition : null);
				if (val2 == null || (int)val2.ElementType.Definition.TypeKind != 2)
				{
					continue;
				}
				IEdmEntityType entityType2 = (IEdmEntityType)val2.ElementType.Definition;
				foreach (IEdmEntitySet item3 in from es in ExtensionMethods.EntitySets(EdmModel.EntityContainer)
					where ((object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)es)).Equals((object)entityType2)
					select es)
				{
					SwaggerPaths.Add(ODataSwaggerUtilities.GetPathForOperationOfEntitySet(item, (IEdmNavigationSource)(object)item3), (JToken)(object)ODataSwaggerUtilities.CreateSwaggerPathForOperationOfEntitySet(item, (IEdmNavigationSource)(object)item3));
				}
			}
		}
	}

	protected virtual void InitializeEnd()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		JObject swaggerTypeDefinitions = SwaggerTypeDefinitions;
		JObject val = new JObject();
		JObject val2 = new JObject();
		JObject val3 = new JObject();
		val3.Add("$ref", JToken.op_Implicit("#/definitions/_InError"));
		val2.Add("error", (JToken)(object)val3);
		val.Add("properties", (JToken)(object)val2);
		swaggerTypeDefinitions.Add("_Error", (JToken)(object)val);
		JObject swaggerTypeDefinitions2 = SwaggerTypeDefinitions;
		JObject val4 = new JObject();
		JObject val5 = new JObject();
		JObject val6 = new JObject();
		val6.Add("type", JToken.op_Implicit("string"));
		val5.Add("code", (JToken)(object)val6);
		JObject val7 = new JObject();
		val7.Add("type", JToken.op_Implicit("string"));
		val5.Add("message", (JToken)(object)val7);
		val4.Add("properties", (JToken)(object)val5);
		swaggerTypeDefinitions2.Add("_InError", (JToken)(object)val4);
	}
}
