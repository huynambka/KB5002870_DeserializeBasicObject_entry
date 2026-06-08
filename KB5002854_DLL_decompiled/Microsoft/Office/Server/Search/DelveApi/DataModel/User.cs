using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public class User : IVersionable<User>
{
	private ulong actorId;

	private string id;

	private List<string> extraEmails;

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
			actorId = ulong.Parse(value, CultureInfo.InvariantCulture);
		}
	}

	[DataMember]
	public string FullName { get; set; }

	[DataMember]
	public string Email { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string UserName { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string OfficeLocation { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string JobTitle { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string ProfileImageAddress { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public double? SocialWeight { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string WorkPhone { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string SipAddress { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string AccountName { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public UserActivity RecentActivity { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<User> Managers { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<User> Directs { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<User> Peers { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<User> WorkingWith { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<User> CommonColleagues { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<User> RelatedPeople { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<Board> Boards { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<ContentItem> DelveInfeed { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<ContentItem> DelveModified { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<ContentItem> DelveTrending { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<ContentItem> DelveRelated { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public bool HasOptedOut { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string PreferredLanguage { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string Department { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public IList<string> ExtraEmails
	{
		get
		{
			if (extraEmails != null)
			{
				return extraEmails;
			}
			if (string.IsNullOrEmpty(WorkEmail))
			{
				return null;
			}
			List<string> list = new List<string>();
			list.Add(WorkEmail);
			return list;
		}
	}

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public Guid? AadObjectId { get; set; }

	internal ulong ActorId
	{
		get
		{
			return actorId;
		}
		set
		{
			actorId = value;
			id = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	internal bool IsMe { get; set; }

	internal int SortRank { get; set; }

	internal string WorkEmail { get; set; }

	public User()
	{
	}

	public User(User user)
	{
		CopyFrom(user);
	}

	internal User(AadGraphUser aadGraphUser)
	{
		if (aadGraphUser != null)
		{
			FullName = aadGraphUser.DisplayName;
			Email = aadGraphUser.Mail;
			AadObjectId = aadGraphUser.ObjectId;
			JobTitle = aadGraphUser.JobTitle;
			OfficeLocation = aadGraphUser.OfficeLocation;
			Department = aadGraphUser.Department;
			SipAddress = aadGraphUser.SipAddress;
			WorkPhone = aadGraphUser.TelephoneNumber;
		}
	}

	protected void CopyFrom(User user)
	{
		Id = user.Id;
		HasOptedOut = user.HasOptedOut;
		FullName = user.FullName;
		Email = user.Email;
		OfficeLocation = user.OfficeLocation;
		Department = user.Department;
		JobTitle = user.JobTitle;
		ProfileImageAddress = user.ProfileImageAddress;
		SocialWeight = user.SocialWeight;
		RecentActivity = user.RecentActivity;
		SortRank = user.SortRank;
		WorkEmail = user.WorkEmail;
		AadObjectId = user.AadObjectId;
		WorkPhone = user.WorkPhone;
		SipAddress = user.SipAddress;
		AccountName = user.AccountName;
		PreferredLanguage = user.PreferredLanguage;
		if (user.extraEmails != null)
		{
			extraEmails = new List<string>(user.extraEmails);
		}
		Directs = ((user.Directs == null) ? null : new List<User>(user.Directs));
		CommonColleagues = ((user.CommonColleagues == null) ? null : new List<User>(user.CommonColleagues));
		WorkingWith = ((user.WorkingWith == null) ? null : new List<User>(user.WorkingWith));
		Peers = ((user.Peers == null) ? null : new List<User>(user.Peers));
		Managers = ((user.Managers == null) ? null : new List<User>(user.Managers));
		RelatedPeople = ((user.RelatedPeople == null) ? null : new List<User>(user.RelatedPeople));
		Boards = ((user.Boards == null) ? null : new List<Board>(user.Boards));
	}

	public virtual User ToVersion(int version)
	{
		if (version == 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}

	public void AddExtraEmail(string email)
	{
		if (extraEmails == null)
		{
			extraEmails = new List<string>();
		}
		extraEmails.Add(email);
	}
}
