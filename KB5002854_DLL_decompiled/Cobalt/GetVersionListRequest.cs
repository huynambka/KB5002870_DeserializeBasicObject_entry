using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[FssHttpSerializable("Versioning", "GetVersionList")]
[Request(RequestCategory.Versioning)]
[RequestSupportsCProtocol]
public class GetVersionListRequest : RequestBase<GetVersionListRequest.InputType, GetVersionListRequest.OutputType>, IRequestFssHttpSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 25u);

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			GetVersionListRequest getVersionListRequest = requestBatch.CreateRequest<GetVersionListRequest>();
			getVersionListRequest.Input = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			writer.Finish();
		}

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
		}

		protected InputType(InputType source)
			: base(source)
		{
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	[RequestOutput]
	public class OutputType : RequestOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 25u);

		public List<FileVersion> Versions { get; set; }

		public OutputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			Request request = requestBatch.GetRequest(requestId);
			request.OutputObject = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			writer.WriteBeginElement(2);
			if (Versions != null)
			{
				foreach (FileVersion version in Versions)
				{
					version?.Serialize(writer, 1, 0);
				}
			}
			writer.WriteEndElement();
			writer.Finish();
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
			Versions = new List<FileVersion>();
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId != 2)
				{
					continue;
				}
				List<FileVersion> list = new List<FileVersion>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						FileVersion item = FileVersion.Deserialize((BinarySerializationReader)serializationReader2);
						list.Add(item);
					}
				}
				Versions = list;
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			Versions = source.Versions.ToList();
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.GetVersionListRequest;

	public override bool FailOnFileNotFound => true;

	public void SerializeVersionListToXml(XmlWriter xmlWriter)
	{
		if (base.Output == null)
		{
			throw new InvalidOperationException("Must have output object to serialize version list");
		}
		Dictionary<UserInfo, int> dictionary = new Dictionary<UserInfo, int>();
		int num = 0;
		checked
		{
			foreach (FileVersion version in base.Output.Versions)
			{
				if (version.LastModifiedBy != null && !dictionary.ContainsKey(version.LastModifiedBy))
				{
					dictionary.Add(version.LastModifiedBy, ++num);
				}
				if (version.Events == null)
				{
					continue;
				}
				foreach (FileVersionEvent @event in version.Events)
				{
					if (@event.User != null && !dictionary.ContainsKey(@event.User))
					{
						dictionary.Add(@event.User, ++num);
					}
				}
			}
			if (num > 0)
			{
				xmlWriter.WriteStartElement("UserTable");
				foreach (UserInfo key in dictionary.Keys)
				{
					xmlWriter.WriteStartElement("User");
					XmlAttributeCache xmlAttributeCache = new XmlAttributeCache();
					xmlAttributeCache.SetAttribute("UserId", dictionary[key]);
					if (key.LoginName != null)
					{
						xmlAttributeCache.SetAttribute("UserLogin", key.LoginName);
					}
					if (key.UserName != null)
					{
						xmlAttributeCache.SetAttribute("UserName", key.UserName);
					}
					if (key.EmailAddress != null)
					{
						xmlAttributeCache.SetAttribute("UserEmailAddress", key.EmailAddress);
					}
					xmlAttributeCache.WriteAttributes(xmlWriter);
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteStartElement("Versions");
		}
		foreach (FileVersion version2 in base.Output.Versions)
		{
			xmlWriter.WriteStartElement("Version");
			XmlAttributeCache xmlAttributeCache2 = new XmlAttributeCache();
			xmlAttributeCache2.SetAttribute("Number", version2.VersionToken.ToString());
			if (version2.IsCurrentVersion)
			{
				xmlAttributeCache2.SetAttribute("IsCurrent", version2.IsCurrentVersion);
			}
			xmlAttributeCache2.SetAttribute("LastModifiedTime", expectedFileTimeUtc: true, version2.LastModified);
			if (version2.LastModifiedBy != null)
			{
				xmlAttributeCache2.SetAttribute("UserId", dictionary[version2.LastModifiedBy]);
			}
			xmlAttributeCache2.WriteAttributes(xmlWriter);
			if (version2.Events != null && version2.Events.Count > 0)
			{
				xmlWriter.WriteStartElement("Events");
				foreach (FileVersionEvent event2 in version2.Events)
				{
					xmlWriter.WriteStartElement("Event");
					XmlAttributeCache xmlAttributeCache3 = new XmlAttributeCache();
					xmlAttributeCache3.SetAttribute("Id", event2.Id);
					xmlAttributeCache3.SetAttribute("Type", (uint)event2.Type);
					xmlAttributeCache3.SetAttribute("CreateTime", expectedFileTimeUtc: true, event2.Time);
					if (event2.User != null)
					{
						xmlAttributeCache3.SetAttribute("UserId", dictionary[event2.User]);
					}
					xmlAttributeCache3.WriteAttributes(xmlWriter);
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	public void DeserializeVersionListFromXml(XmlReader xmlReader)
	{
		if (base.Output == null)
		{
			base.Output = new OutputType();
		}
		base.Output.Versions = new List<FileVersion>();
		XmlReader xmlReader2 = xmlReader.ReadSubtree();
		Dictionary<int, UserInfo> dictionary = new Dictionary<int, UserInfo>();
		while (xmlReader2.Read())
		{
			if (xmlReader2.IsStartElement("UserTable"))
			{
				XmlReader xmlReader3 = xmlReader2.ReadSubtree();
				while (xmlReader3.ReadToFollowing("User"))
				{
					XmlAttributeCache xmlAttributeCache = new XmlAttributeCache(xmlReader3);
					dictionary.Add(xmlAttributeCache.AttributeAsInt("UserId"), new UserInfo
					{
						UserName = (xmlAttributeCache.HasAttribute("UserName") ? xmlAttributeCache.AttributeAsString("UserName") : null),
						LoginName = (xmlAttributeCache.HasAttribute("UserLogin") ? xmlAttributeCache.AttributeAsString("UserLogin") : null),
						EmailAddress = (xmlAttributeCache.HasAttribute("UserEmailAddress") ? xmlAttributeCache.AttributeAsString("UserEmailAddress") : null)
					});
				}
			}
			else if (xmlReader2.IsStartElement("Versions"))
			{
				break;
			}
		}
		if (!xmlReader2.IsStartElement("Versions"))
		{
			return;
		}
		while (xmlReader2.ReadToFollowing("Version"))
		{
			XmlAttributeCache xmlAttributeCache2 = new XmlAttributeCache(xmlReader2);
			if (!VersionToken.TryParse(xmlAttributeCache2.AttributeAsString("Number"), out var versionToken))
			{
				throw new ErrorExceptionTag(36844451u, ErrorValue.InvalidSerialization, "Invalid version token");
			}
			FileVersion fileVersion = new FileVersion();
			fileVersion.VersionToken = versionToken;
			fileVersion.IsCurrentVersion = xmlAttributeCache2.AttributeAsBool("IsCurrent", false);
			fileVersion.LastModified = xmlAttributeCache2.AttributeAsDateTime("LastModifiedTime", expectedFileTimeUtc: true);
			fileVersion.Events = new List<FileVersionEvent>();
			FileVersion fileVersion2 = fileVersion;
			if (xmlAttributeCache2.HasAttribute("UserId"))
			{
				int num = xmlAttributeCache2.AttributeAsInt("UserId");
				try
				{
					fileVersion2.LastModifiedBy = dictionary[num];
				}
				catch (KeyNotFoundException)
				{
					throw new ErrorExceptionTag(35131422u, ErrorValue.InvalidSerialization, $"Version {fileVersion2.VersionToken}. serialized with userId={num} which isn't serialized in user table");
				}
			}
			XmlReader xmlReader4 = xmlReader2.ReadSubtree();
			while (xmlReader4.ReadToFollowing("Event"))
			{
				XmlAttributeCache xmlAttributeCache3 = new XmlAttributeCache(xmlReader4);
				FileVersionEvent fileVersionEvent = new FileVersionEvent();
				fileVersionEvent.Id = xmlAttributeCache3.AttributeAsInt("Id");
				fileVersionEvent.Type = (VersionEventType)xmlAttributeCache3.AttributeAsUint("Type");
				fileVersionEvent.Time = xmlAttributeCache3.AttributeAsDateTime("CreateTime", expectedFileTimeUtc: true);
				FileVersionEvent fileVersionEvent2 = fileVersionEvent;
				if (xmlAttributeCache3.HasAttribute("UserId"))
				{
					int num2 = xmlAttributeCache3.AttributeAsInt("UserId");
					try
					{
						fileVersionEvent2.User = dictionary[num2];
					}
					catch (KeyNotFoundException)
					{
						throw new ErrorExceptionTag(35131423u, ErrorValue.InvalidSerialization, $"VersionEvent={fileVersionEvent2.Id} serialized with userId={num2} which isn't serialized in user table");
					}
				}
				fileVersion2.Events.Add(fileVersionEvent2);
			}
			base.Output.Versions.Add(fileVersion2);
		}
	}

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void SerializeRequestInputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlReader xmlReader)
	{
	}

	public void DeserializeRequestOutputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
	}
}
