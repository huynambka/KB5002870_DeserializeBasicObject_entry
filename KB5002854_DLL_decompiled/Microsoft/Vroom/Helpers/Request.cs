using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace Microsoft.Vroom.Helpers;

public class Request
{
	public class Builder
	{
		private readonly Request request;

		public Builder(DataProvider dataProvider, string sender)
			: this(null, null, dataProvider, sender)
		{
		}

		[Obsolete("This constructor is obsolete. Please use the other one.")]
		public Builder(Uri uri, string queryTemplate, DataProvider dataProvider, string sender)
		{
			request = new Request(uri, queryTemplate, dataProvider)
			{
				Method = HttpMethod.Get,
				LoggingProperties = null,
				Body = null,
				BinaryBody = null,
				ContentType = "application/json;odata=verbose",
				Accept = "application/json",
				SpoUrl = null,
				ExtraHeaders = null,
				OnFailureFunc = null,
				ExtraCookies = null,
				Sender = sender
			};
		}

		public Builder Uri(string endpoint, string queryTemplate = null, params object[] args)
		{
			request.Uri = ((!string.IsNullOrEmpty(queryTemplate)) ? new Uri(endpoint + string.Format(queryTemplate, args)) : new Uri(endpoint));
			request.QueryTemplate = queryTemplate;
			return this;
		}

		public Builder Uri(string endpoint, RequestQueryTemplate queryTemplate, params object[] args)
		{
			string value = null;
			if (queryTemplate != null)
			{
				value = queryTemplate.QueryTemplate;
			}
			request.Uri = ((!string.IsNullOrEmpty(value)) ? new Uri(endpoint + string.Format(queryTemplate.QueryTemplate, args)) : new Uri(endpoint));
			request.QueryTemplate = queryTemplate?.QueryTemplate;
			request.QueryName = queryTemplate?.QueryName;
			return this;
		}

		public Builder Uri<T>(string endpoint, TypedRequestQueryTemplate<T> queryTemplate, T args) where T : struct
		{
			request.Uri = new Uri(endpoint + queryTemplate.FormatQuery(args));
			request.QueryTemplate = queryTemplate.QueryTemplate;
			request.QueryName = queryTemplate.QueryName;
			return this;
		}

		public Builder Uri(Uri uri)
		{
			request.Uri = uri;
			return this;
		}

		public Builder Post(string body)
		{
			request.Method = HttpMethod.Post;
			request.Body = body;
			return this;
		}

		public Builder Put(byte[] body)
		{
			request.Method = HttpMethod.Put;
			request.BinaryBody = body;
			return this;
		}

		public Builder Patch(string body)
		{
			request.Method = new HttpMethod("PATCH");
			request.Body = body;
			return this;
		}

		public Builder Method(HttpMethod method)
		{
			request.Method = method;
			return this;
		}

		public Builder LoggingProperties(Dictionary<string, string> loggingProperties)
		{
			if (loggingProperties != null)
			{
				if (request.LoggingProperties != null)
				{
					foreach (KeyValuePair<string, string> loggingProperty in loggingProperties)
					{
						request.LoggingProperties.Add(loggingProperty.Key, loggingProperty.Value);
					}
				}
				else
				{
					request.LoggingProperties = new Dictionary<string, string>(loggingProperties);
				}
			}
			return this;
		}

		public Builder ContentType(string contentType)
		{
			request.ContentType = contentType;
			return this;
		}

		public Builder Accept(string accept)
		{
			request.Accept = accept;
			return this;
		}

		public Builder TargetMailboxOid(string targetMailboxOid)
		{
			request.TargetMailboxOid = targetMailboxOid;
			return this;
		}

		public Builder TargetMailboxSmtp(string targetMailboxSmtp)
		{
			request.TargetMailboxSmtp = targetMailboxSmtp;
			return this;
		}

		public Builder TargetTenandId(Guid targetTenantId)
		{
			request.TargetTenantId = targetTenantId;
			return this;
		}

		public Builder ExtraHeaders(Dictionary<string, string> extraHeaders)
		{
			if (request.ExtraHeaders != null)
			{
				foreach (KeyValuePair<string, string> extraHeader in extraHeaders)
				{
					request.ExtraHeaders[extraHeader.Key] = extraHeader.Value;
				}
			}
			else
			{
				request.ExtraHeaders = new Dictionary<string, string>(extraHeaders);
			}
			return this;
		}

		public Builder ExtraCookies(Dictionary<string, string> cookies)
		{
			request.ExtraCookies = cookies;
			return this;
		}

		public Builder QosErrorMapper(QosErrorMapper errorMapper)
		{
			request.QosErrorMapper = errorMapper;
			return this;
		}

		public Builder OnFailure(Func<HttpWebResponse, WebException, Task<bool>> onFailure)
		{
			request.OnFailureFunc = onFailure;
			return this;
		}

		public Builder SpoUrl(Uri spoUrl)
		{
			request.SpoUrl = spoUrl;
			return this;
		}

		public Builder UserAgent(string userAgent)
		{
			request.UserAgent = userAgent;
			return this;
		}

		public Builder TargetUserType(string targetUserRecipientType, string targetUserRecipientTypeDetails)
		{
			request.TargetUserRecipientType = targetUserRecipientType;
			request.TargetUserRecipientTypeDetails = targetUserRecipientTypeDetails;
			return this;
		}

		public Builder ScenarioTags(params string[] scenarioTags)
		{
			request.ScenarioTags = scenarioTags;
			return this;
		}

		public Request Build()
		{
			return request;
		}
	}

	public Uri Uri { get; set; }

	public HttpMethod Method { get; private set; }

	public Dictionary<string, string> LoggingProperties { get; private set; }

	public bool WasErrorTreated { get; set; }

	public string QueryName { get; set; }

	public string QueryTemplate { get; set; }

	public DataProvider DataProvider { get; private set; }

	public string Body { get; private set; }

	public byte[] BinaryBody { get; private set; }

	public string ContentType { get; private set; }

	public string Accept { get; private set; }

	public Dictionary<string, string> ExtraHeaders { get; private set; }

	public Func<HttpWebResponse, WebException, Task<bool>> OnFailureFunc { get; private set; }

	public QosErrorMapper QosErrorMapper { get; private set; }

	public Func<HttpStatusCode, string, string> ExpectedErrorMapper { get; private set; }

	public Uri SpoUrl { get; private set; }

	public string UserAgent { get; private set; }

	public Dictionary<string, string> ExtraCookies { get; private set; }

	public string Sender { get; private set; }

	public string TargetUserRecipientType { get; private set; }

	public string TargetUserRecipientTypeDetails { get; private set; }

	public string[] ScenarioTags { get; private set; }

	public string TargetMailboxOid { get; private set; }

	public string TargetMailboxSmtp { get; private set; }

	public Guid TargetTenantId { get; private set; }

	private Request(Uri uri, string queryTemplate, DataProvider dataProvider)
	{
		Uri = uri;
		QueryTemplate = queryTemplate;
		DataProvider = dataProvider;
	}
}
