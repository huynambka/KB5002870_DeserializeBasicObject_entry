using System.Runtime.Serialization;

namespace Microsoft.Office.Web.ActivityManagement;

[DataContract]
public class Person
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string PictureUrl { get; set; }

	[DataMember]
	public string Id { get; set; }

	[DataMember]
	public string Provider { get; set; }

	[DataMember]
	public RelationshipType Relationship { get; set; }

	[DataMember]
	public string Email { get; set; }

	public Person(string name = null, string pictureUrl = null, string id = null, string provider = null, RelationshipType relationship = RelationshipType.None, string email = null)
	{
		Name = name;
		PictureUrl = pictureUrl;
		Id = id;
		Provider = provider;
		Relationship = relationship;
		Email = email;
	}

	public bool HasRelationship(RelationshipType type)
	{
		return (Relationship & type) == type;
	}
}
