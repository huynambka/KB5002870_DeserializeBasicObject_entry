using System;
using Cobalt.Base;

namespace Cobalt;

public class EditorsTableEditor
{
	public CobaltUser User { get; private set; }

	public ArrayGuid ClientId { get; private set; }

	public DateTime Timeout { get; private set; }

	public bool HasEditPermission { get; set; }

	public EditorsTableEditor(CobaltUser user, ArrayGuid clientId, DateTime timeout, bool hasEditPermission)
	{
		User = user;
		ClientId = clientId;
		Timeout = timeout;
		HasEditPermission = hasEditPermission;
	}
}
