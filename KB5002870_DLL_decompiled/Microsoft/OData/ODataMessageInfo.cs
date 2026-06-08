using System;
using System.IO;
using System.Text;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

public sealed class ODataMessageInfo
{
	public ODataMediaType MediaType { get; set; }

	public Encoding Encoding { get; set; }

	public IEdmModel Model { get; set; }

	public bool IsResponse { get; set; }

	public IODataPayloadUriConverter PayloadUriConverter { get; set; }

	public IServiceProvider Container { get; set; }

	public bool IsAsync { get; set; }

	public Stream MessageStream { get; set; }

	internal ODataPayloadKind PayloadKind { get; set; }
}
