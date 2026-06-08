using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class CommentManager : IDisposable, ICloneable
{
	private string etag;

	private readonly ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();

	private List<Author> m_listAuthors = new List<Author>();

	private List<Comment> m_listComments = new List<Comment>();

	public string ETag
	{
		get
		{
			return etag;
		}
		internal set
		{
			etag = value;
		}
	}

	public ReaderWriterLockSlim RWLock => rwLock;

	public CommentManager(string etag)
	{
		this.etag = etag;
	}

	public object Clone()
	{
		CommentManager clone = new CommentManager(etag);
		IterateAuthors(delegate(Author author)
		{
			clone.AddAuthor((Author)author.Clone());
		});
		IterateComments(delegate(Comment comment)
		{
			clone.AddComment((Comment)comment.Clone());
		});
		return clone;
	}

	public void Dispose()
	{
		rwLock.Dispose();
	}

	public bool HasAnyComments()
	{
		return m_listComments.Count > 0;
	}

	public bool HasAnyComments(long pageID)
	{
		Comment comment = m_listComments.Find((Comment comment2) => comment2.PageID == pageID);
		return comment != null;
	}

	public void IterateAuthors(Action<Author> action)
	{
		m_listAuthors.ForEach(action);
	}

	public void IterateComments(Action<Comment> action)
	{
		m_listComments.ForEach(action);
	}

	public Author FindAuthorByID(long authorID)
	{
		return m_listAuthors.Find((Author author) => author.AuthorID == authorID);
	}

	public Author FindAuthorByFriendlyName(string name)
	{
		return m_listAuthors.Find((Author author) => author.FriendlyName == name);
	}

	public long GetNextCommentID()
	{
		long highestID = -1L;
		m_listComments.ForEach(delegate(Comment comment)
		{
			highestID = Math.Max(comment.CommentID, highestID);
		});
		return checked(highestID + 1);
	}

	public long GetNextAuthorID()
	{
		long highestID = -1L;
		m_listAuthors.ForEach(delegate(Author author)
		{
			highestID = Math.Max(author.AuthorID, highestID);
		});
		return checked(highestID + 1);
	}

	public bool ResolveToExistingAuthor(ref Author author)
	{
		Author authorToFind = author;
		Author author2 = m_listAuthors.Find((Author authorCandidate) => Author.AuthorsMatch(authorCandidate, authorToFind));
		if (author2 != null)
		{
			author = author2;
		}
		return author2 != null;
	}

	public bool AuthorInUse(long authorID)
	{
		return null != m_listAuthors.Find((Author author) => author.AuthorID == authorID);
	}

	public Comment FindCommentByID(long commentID)
	{
		return m_listComments.Find((Comment comment) => comment.CommentID == commentID);
	}

	public void AddAuthor(Author author)
	{
		m_listAuthors.Add(author);
	}

	public void AddComment(Comment comment)
	{
		m_listComments.Add(comment);
	}

	public void RemoveComment(long commentID)
	{
		m_listComments.Remove(FindCommentByID(commentID));
	}
}
