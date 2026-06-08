using System;

namespace Microsoft.SharePoint.Dsp;

[Obsolete("Use the Lists web service instead.")]
internal class Errors
{
	internal const string ACCESSDENIED = "You are not authorized to view this page.";

	internal const string AUTH = "Failed to authenticate user. Check the 'authentication' header and make sure the user credentials provide adequate permissions to access the data source.";

	internal const string AUTHNOTSUPPORTED = "The specified authentication method is not supported by this data source.";

	internal const string MISSINGUID = "The 'userId' element cannot have empty content.";

	internal const string ACCESSCHECKFAILED = "Failed to verify user permissions.";

	internal const string ATTRREQUIRED = "Missing required attribute '{0}' in the '{1}' element.";

	internal const string BADALIAS = "Alias for field {0} has incorrect syntax.";

	internal const string DUPFIELDS = "Fields {0} and {1} have matching names and/or aliases. Multiple fields with the same alias or field name cannot be selected.";

	internal const string DUPPARAMS = "The parameter '{0}' was specified more than once in the query.";

	internal const string ELMDUPLICATE = "Duplicate element '{0}' found in the request. Only one instance of this element is allowed in a request message.";

	internal const string ELMREQUIRED = "Missing required element '{0}'.";

	internal const string INVALIDATTR = "Invalid attribute value for the '{0}' attribute.";

	internal const string MQFILTER = "This version of the data retrieval service supports equality filtering on the 'serverParameters' and the 'unsafe' attribute only when querying for metadata.";

	internal const string MQSORT = "This version of the data retrieval service does not support sorting when querying for metadata.";

	internal const string WRONGMETHOD = "This data retrieval service does not support the method specified in the 'request' header.";

	internal const string NOALIAS = "The 'Alias' attribute is not supported for metadata queries.";

	internal const string NOCONTENT = "Request is empty.";

	internal const string FIELDS = "The 'Fields' element must be present and must contain at least one child element.";

	internal const string FIELDNAME = "Incorrect field name in the '{0}' element.  Check the field name and make sure it is spelled correctly.";

	internal const string FIELDNAMEGEN = "Incorrect field name.";

	internal const string NOPIFILTER = "Cannot specify output fields, filters, ordering or server parameters on a ServerParameterInfo query.";

	internal const string NOROOT = "Either the 'dataRoot' header element is missing or the 'root' element has empty content.";

	internal const string NOSERVERPARAMS = "No ServerParameters are allowed when querying for metadata.";

	internal const string REQUESTTOOLONG = "Request is too long. A request can contain a maximum of 65,536 characters.";

	internal const string SELECT = "Syntax error in the select expression.";

	internal const string SYNTAXERROR = "Query syntax error near '{0}'.";

	internal const string SYNTAXERRORGEN = "Query syntax error in request.";

	internal const string SYSQUERYSUPPORT = "The data retrieval service does not support projection, filtering, or ordering for system queries.";

	internal const string TOOMANYFIELDS = "Too many fields selected.";

	internal const string UNKNOWNQMETHOD = "This data retrieval service does not support the '{0}' method.";

	internal const string VERSION = "This data retrieval service does not support the version specified in the request.";

	internal const string WRONGSYSQUERY = "The system document supports only four elements: versions, querySupport, dataRoot and authentication.";

	internal const string NOPTQUERY = "This data retrieval service does not support pass-through queries.";

	internal const string CONNET = "Cannot connect to data server.";

	internal const string DATASOURCEERROR = "The server for the data source returned an error when trying to execute your query. Check the format and content of your query and try again. If the problem persists, contact the server administrator.";

	internal const string ERROREXEC = "Cannot execute query.";

	internal const string FILTERNOTSUPPORTED = "Some or all of the given fields are not filterable.";

	internal const string INVALIDARG = "Invalid arguments.";

	internal const string INVALIDFIELD = "Field {0} is not a member of the selected object.";

	internal const string INVALIDSTAGE = "Invalid stage when pre-processing the soap message.";

	internal const string MISSINGPARAM = "One or more required parameters wasn't specified in the query.";

	internal const string NOLOCALHOST = "The 'localhost' dataRoot is not supported.";

	internal const string ORDERNOTSUPPORTED = "Some or all of the given fields cannot be sorted.";

	internal const string QUERYTOOCOMPLEX = "The query is too complex. The maximum complexity level is {0}.";

	internal const string SYSQUERYEXEC = "Error occurred when executing system query.";

	internal const string UNKNOWN = "Unknown server processing error.";

	internal const string PAGINGSUPPORT = "Paging is only supported on non-PassThrough data queries.";

	internal const string CONFIGERROR = "There was an error reading the configuration from the SharePoint site.";

	internal const string DISABLED = "The DSP adapter you are trying to use has been disabled by the site administrator.";

	internal const string PROVIDER = "The OLE DB provider you are trying to use has not been enabled by the site administrator.";

	private Errors()
	{
	}
}
