using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Likes;

[ClientCallableType(Name = "userEntity", ServerTypeId = "EC921C23-33E4-426C-B4DA-7CC45C854116", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class LikeEntity
{
	private readonly SPLikeInformation likeInformation;

	[ClientCallableProperty(Name = "name")]
	internal string Name => likeInformation.User.DisplayName;

	[ClientCallableProperty(Name = "loginName")]
	internal string LoginName => likeInformation.User.LoginName;

	[ClientCallableProperty(Name = "id")]
	internal int Id => likeInformation.User.PrincipalId;

	[ClientCallableProperty(Name = "email")]
	internal string Email => likeInformation.User.Email;

	[ClientCallableProperty(Name = "creationDate")]
	internal DateTime CreationDate => likeInformation.DateTime;

	internal LikeEntity(SPLikeInformation likeInformation)
	{
		if (likeInformation == null)
		{
			throw new ArgumentNullException("likeInformation");
		}
		if (likeInformation.User != null)
		{
			_ = likeInformation.DateTime;
			this.likeInformation = likeInformation;
			return;
		}
		throw new NotSupportedException("Incomplete information to construct a LikeEntity object");
	}
}
