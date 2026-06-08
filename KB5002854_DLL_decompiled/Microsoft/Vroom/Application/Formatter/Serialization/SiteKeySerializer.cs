using System;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models.Keys;
using OneDrive.DotNetUtilities.Extensions;

namespace Microsoft.Vroom.Application.Formatter.Serialization;

[ServiceImplementation(typeof(IStringSerializer<SiteKey>))]
[SingletonLifetime]
internal class SiteKeySerializer : IStringSerializer<SiteKey>
{
	private static readonly char[] Separator = new char[1] { ',' };

	public string Serialize(SiteKey instance)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)instance, "instance");
		return string.Join(",", instance.HostName, instance.SiteId, instance.WebId);
	}

	public SiteKey Deserialize(string serialized)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		if (string.IsNullOrEmpty(serialized))
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The value for the site key cannot be blank")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36227018u));
		}
		string hostName = null;
		Guid result = VroomSPConstants.RootSiteId;
		Guid result2 = VroomSPConstants.RootWebId;
		string[] array = serialized.Split(Separator, 3);
		int num = 0;
		if (array.Length > 1)
		{
			hostName = array[num++];
		}
		string text = array[num++];
		if (array.Length != num || !StringExtensions.IEquals(text, "root"))
		{
			if (!Guid.TryParse(text, out result))
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Provided identifier is malformed - site collection id is not valid")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36227019u));
			}
			if (array.Length > num && !Guid.TryParse(array[num], out result2))
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Provided identifier is malformed - site id is not valid")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36227020u));
			}
		}
		return new SiteKey(hostName, result, result2);
	}
}
