using System;
using System.Security;

namespace Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

internal interface ICertificateFactory
{
	ICertificateWrapper Import(byte[] certificate, SecureString certificatePassword);

	ICertificateWrapper IssueSelfSigned(Guid tenant, string farmLabel);
}
