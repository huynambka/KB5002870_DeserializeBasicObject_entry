using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.OData.Properties;
using System.Web.OData.Routing.Template;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing;

public class DefaultODataPathHandler : IODataPathHandler, IODataPathTemplateHandler
{
	public ODataUrlKeyDelimiter UrlKeyDelimiter { get; set; }

	public virtual ODataPath Parse(string serviceRoot, string odataPath, IServiceProvider requestContainer)
	{
		if (serviceRoot == null)
		{
			throw Error.ArgumentNull("serviceRoot");
		}
		if (odataPath == null)
		{
			throw Error.ArgumentNull("odataPath");
		}
		if (requestContainer == null)
		{
			throw Error.ArgumentNull("requestContainer");
		}
		return Parse(serviceRoot, odataPath, requestContainer, template: false);
	}

	public virtual ODataPathTemplate ParseTemplate(string odataPathTemplate, IServiceProvider requestContainer)
	{
		if (odataPathTemplate == null)
		{
			throw Error.ArgumentNull("odataPathTemplate");
		}
		if (requestContainer == null)
		{
			throw Error.ArgumentNull("requestContainer");
		}
		return Templatify(Parse(null, odataPathTemplate, requestContainer, template: true), odataPathTemplate);
	}

	public virtual string Link(ODataPath path)
	{
		if (path == null)
		{
			throw Error.ArgumentNull("path");
		}
		return path.ToString();
	}

	private ODataPath Parse(string serviceRoot, string odataPath, IServiceProvider requestContainer, bool template)
	{
		//IL_009d: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		Uri uri = null;
		Uri uri2 = null;
		NameValueCollection nameValueCollection = null;
		IEdmModel requiredService = ServiceProviderServiceExtensions.GetRequiredService<IEdmModel>(requestContainer);
		ODataUriParser val;
		if (template)
		{
			val = new ODataUriParser(requiredService, new Uri(odataPath, UriKind.Relative), requestContainer);
			val.EnableUriTemplateParsing = true;
		}
		else
		{
			uri = new Uri(serviceRoot.EndsWith("/", StringComparison.Ordinal) ? serviceRoot : (serviceRoot + "/"));
			uri2 = new Uri(uri, odataPath);
			nameValueCollection = UriExtensions.ParseQueryString(uri2);
			val = new ODataUriParser(requiredService, uri, uri2, requestContainer);
		}
		if (UrlKeyDelimiter != null)
		{
			val.UrlKeyDelimiter = UrlKeyDelimiter;
		}
		else
		{
			val.UrlKeyDelimiter = ODataUrlKeyDelimiter.Parentheses;
		}
		UnresolvedPathSegment unresolvedPathSegment = null;
		KeySegment val2 = null;
		ODataPath val3;
		try
		{
			val3 = val.ParsePath();
		}
		catch (ODataUnrecognizedPathException ex)
		{
			ODataUnrecognizedPathException ex2 = ex;
			if (ex2.ParsedSegments == null || !ex2.ParsedSegments.Any() || (!(ex2.ParsedSegments.Last().EdmType is IEdmComplexType) && !(ex2.ParsedSegments.Last().EdmType is IEdmEntityType)) || !(ex2.CurrentSegment != "$count"))
			{
				throw;
			}
			if (ex2.UnparsedSegments.Any())
			{
				throw new ODataException(Error.Format(SRResources.InvalidPathSegment, ex2.UnparsedSegments.First(), ex2.CurrentSegment));
			}
			val3 = new ODataPath(ex2.ParsedSegments);
			unresolvedPathSegment = new UnresolvedPathSegment(ex2.CurrentSegment);
		}
		if (!template && val3.LastSegment is NavigationPropertyLinkSegment)
		{
			IEdmType edmType = val3.LastSegment.EdmType;
			IEdmCollectionType val4 = (IEdmCollectionType)(object)((edmType is IEdmCollectionType) ? edmType : null);
			if (val4 != null)
			{
				EntityIdSegment val5 = null;
				bool flag = false;
				try
				{
					val5 = val.ParseEntityId();
					if (val5 != null)
					{
						ODataUriParser val6 = new ODataUriParser(requiredService, uri, val5.Id, requestContainer);
						ODataPathSegment lastSegment = val6.ParsePath().LastSegment;
						val2 = (KeySegment)(object)((lastSegment is KeySegment) ? lastSegment : null);
					}
				}
				catch (ODataException)
				{
					flag = true;
				}
				if (flag || (val5 != null && (val2 == null || (!EdmTypeSemantics.IsOrInheritsFrom(((ODataPathSegment)val2).EdmType, val4.ElementType.Definition) && !EdmTypeSemantics.IsOrInheritsFrom(val4.ElementType.Definition, ((ODataPathSegment)val2).EdmType)))))
				{
					throw new ODataException(Error.Format(SRResources.InvalidDollarId, nameValueCollection.Get("$id")));
				}
			}
		}
		val3.WalkWith((PathSegmentHandler)(object)new DefaultODataPathValidator(requiredService));
		List<ODataPathSegment> list = ODataPathSegmentTranslator.Translate(requiredService, val3, val.ParameterAliasNodes).ToList();
		if (unresolvedPathSegment != null)
		{
			list.Add((ODataPathSegment)(object)unresolvedPathSegment);
		}
		if (!template)
		{
			AppendIdForRef(list, val2);
		}
		ODataPath oDataPath = new ODataPath((IEnumerable<ODataPathSegment>)list);
		oDataPath.ODLPath = val3;
		return oDataPath;
	}

	private static void AppendIdForRef(IList<ODataPathSegment> segments, KeySegment id)
	{
		if (id != null && segments.Last() is NavigationPropertyLinkSegment)
		{
			segments.Add((ODataPathSegment)(object)id);
		}
	}

	private static ODataPathTemplate Templatify(ODataPath path, string pathTemplate)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (path == null)
		{
			throw new ODataException(Error.Format(SRResources.InvalidODataPathTemplate, pathTemplate));
		}
		ODataPathSegmentTemplateTranslator translator = new ODataPathSegmentTemplateTranslator();
		IEnumerable<ODataPathSegmentTemplate> segments = path.Segments.Select(delegate(ODataPathSegment e)
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (e is UnresolvedPathSegment unresolvedPathSegment)
			{
				throw new ODataException(Error.Format(SRResources.UnresolvedPathSegmentInTemplate, unresolvedPathSegment, pathTemplate));
			}
			return e.TranslateWith<ODataPathSegmentTemplate>((PathSegmentTranslator<ODataPathSegmentTemplate>)translator);
		});
		return new ODataPathTemplate(segments);
	}
}
