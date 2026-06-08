using System;

namespace Microsoft.SharePoint.Dsp
{
	// Token: 0x02002DE5 RID: 11749
	[Obsolete("Use the Lists web service instead.")]
	internal class Errors
	{
		// Token: 0x0601C7A1 RID: 116641 RVA: 0x009BAD24 File Offset: 0x009B8F24
		private Errors()
		{
		}

		// Token: 0x04017BC1 RID: 97217
		internal const string ACCESSDENIED = "You are not authorized to view this page.";

		// Token: 0x04017BC2 RID: 97218
		internal const string AUTH = "Failed to authenticate user. Check the 'authentication' header and make sure the user credentials provide adequate permissions to access the data source.";

		// Token: 0x04017BC3 RID: 97219
		internal const string AUTHNOTSUPPORTED = "The specified authentication method is not supported by this data source.";

		// Token: 0x04017BC4 RID: 97220
		internal const string MISSINGUID = "The 'userId' element cannot have empty content.";

		// Token: 0x04017BC5 RID: 97221
		internal const string ACCESSCHECKFAILED = "Failed to verify user permissions.";

		// Token: 0x04017BC6 RID: 97222
		internal const string ATTRREQUIRED = "Missing required attribute '{0}' in the '{1}' element.";

		// Token: 0x04017BC7 RID: 97223
		internal const string BADALIAS = "Alias for field {0} has incorrect syntax.";

		// Token: 0x04017BC8 RID: 97224
		internal const string DUPFIELDS = "Fields {0} and {1} have matching names and/or aliases. Multiple fields with the same alias or field name cannot be selected.";

		// Token: 0x04017BC9 RID: 97225
		internal const string DUPPARAMS = "The parameter '{0}' was specified more than once in the query.";

		// Token: 0x04017BCA RID: 97226
		internal const string ELMDUPLICATE = "Duplicate element '{0}' found in the request. Only one instance of this element is allowed in a request message.";

		// Token: 0x04017BCB RID: 97227
		internal const string ELMREQUIRED = "Missing required element '{0}'.";

		// Token: 0x04017BCC RID: 97228
		internal const string INVALIDATTR = "Invalid attribute value for the '{0}' attribute.";

		// Token: 0x04017BCD RID: 97229
		internal const string MQFILTER = "This version of the data retrieval service supports equality filtering on the 'serverParameters' and the 'unsafe' attribute only when querying for metadata.";

		// Token: 0x04017BCE RID: 97230
		internal const string MQSORT = "This version of the data retrieval service does not support sorting when querying for metadata.";

		// Token: 0x04017BCF RID: 97231
		internal const string WRONGMETHOD = "This data retrieval service does not support the method specified in the 'request' header.";

		// Token: 0x04017BD0 RID: 97232
		internal const string NOALIAS = "The 'Alias' attribute is not supported for metadata queries.";

		// Token: 0x04017BD1 RID: 97233
		internal const string NOCONTENT = "Request is empty.";

		// Token: 0x04017BD2 RID: 97234
		internal const string FIELDS = "The 'Fields' element must be present and must contain at least one child element.";

		// Token: 0x04017BD3 RID: 97235
		internal const string FIELDNAME = "Incorrect field name in the '{0}' element.  Check the field name and make sure it is spelled correctly.";

		// Token: 0x04017BD4 RID: 97236
		internal const string FIELDNAMEGEN = "Incorrect field name.";

		// Token: 0x04017BD5 RID: 97237
		internal const string NOPIFILTER = "Cannot specify output fields, filters, ordering or server parameters on a ServerParameterInfo query.";

		// Token: 0x04017BD6 RID: 97238
		internal const string NOROOT = "Either the 'dataRoot' header element is missing or the 'root' element has empty content.";

		// Token: 0x04017BD7 RID: 97239
		internal const string NOSERVERPARAMS = "No ServerParameters are allowed when querying for metadata.";

		// Token: 0x04017BD8 RID: 97240
		internal const string REQUESTTOOLONG = "Request is too long. A request can contain a maximum of 65,536 characters.";

		// Token: 0x04017BD9 RID: 97241
		internal const string SELECT = "Syntax error in the select expression.";

		// Token: 0x04017BDA RID: 97242
		internal const string SYNTAXERROR = "Query syntax error near '{0}'.";

		// Token: 0x04017BDB RID: 97243
		internal const string SYNTAXERRORGEN = "Query syntax error in request.";

		// Token: 0x04017BDC RID: 97244
		internal const string SYSQUERYSUPPORT = "The data retrieval service does not support projection, filtering, or ordering for system queries.";

		// Token: 0x04017BDD RID: 97245
		internal const string TOOMANYFIELDS = "Too many fields selected.";

		// Token: 0x04017BDE RID: 97246
		internal const string UNKNOWNQMETHOD = "This data retrieval service does not support the '{0}' method.";

		// Token: 0x04017BDF RID: 97247
		internal const string VERSION = "This data retrieval service does not support the version specified in the request.";

		// Token: 0x04017BE0 RID: 97248
		internal const string WRONGSYSQUERY = "The system document supports only four elements: versions, querySupport, dataRoot and authentication.";

		// Token: 0x04017BE1 RID: 97249
		internal const string NOPTQUERY = "This data retrieval service does not support pass-through queries.";

		// Token: 0x04017BE2 RID: 97250
		internal const string CONNET = "Cannot connect to data server.";

		// Token: 0x04017BE3 RID: 97251
		internal const string DATASOURCEERROR = "The server for the data source returned an error when trying to execute your query. Check the format and content of your query and try again. If the problem persists, contact the server administrator.";

		// Token: 0x04017BE4 RID: 97252
		internal const string ERROREXEC = "Cannot execute query.";

		// Token: 0x04017BE5 RID: 97253
		internal const string FILTERNOTSUPPORTED = "Some or all of the given fields are not filterable.";

		// Token: 0x04017BE6 RID: 97254
		internal const string INVALIDARG = "Invalid arguments.";

		// Token: 0x04017BE7 RID: 97255
		internal const string INVALIDFIELD = "Field {0} is not a member of the selected object.";

		// Token: 0x04017BE8 RID: 97256
		internal const string INVALIDSTAGE = "Invalid stage when pre-processing the soap message.";

		// Token: 0x04017BE9 RID: 97257
		internal const string MISSINGPARAM = "One or more required parameters wasn't specified in the query.";

		// Token: 0x04017BEA RID: 97258
		internal const string NOLOCALHOST = "The 'localhost' dataRoot is not supported.";

		// Token: 0x04017BEB RID: 97259
		internal const string ORDERNOTSUPPORTED = "Some or all of the given fields cannot be sorted.";

		// Token: 0x04017BEC RID: 97260
		internal const string QUERYTOOCOMPLEX = "The query is too complex. The maximum complexity level is {0}.";

		// Token: 0x04017BED RID: 97261
		internal const string SYSQUERYEXEC = "Error occurred when executing system query.";

		// Token: 0x04017BEE RID: 97262
		internal const string UNKNOWN = "Unknown server processing error.";

		// Token: 0x04017BEF RID: 97263
		internal const string PAGINGSUPPORT = "Paging is only supported on non-PassThrough data queries.";

		// Token: 0x04017BF0 RID: 97264
		internal const string CONFIGERROR = "There was an error reading the configuration from the SharePoint site.";

		// Token: 0x04017BF1 RID: 97265
		internal const string DISABLED = "The DSP adapter you are trying to use has been disabled by the site administrator.";

		// Token: 0x04017BF2 RID: 97266
		internal const string PROVIDER = "The OLE DB provider you are trying to use has not been enabled by the site administrator.";
	}
}
