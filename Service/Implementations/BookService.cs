using Library.Dtos;
using Library.Models;
using Library.Repository.Interfaces;
using Library.Results;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Library.Service.Implementations;

public class BookService : IBookService
{
    // ckeck null preferences
    private readonly IBookRepository _bookRepository;
    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }
    public ServiceResult<Book> Add(AddBookDto newBook)
    {
        if (newBook == null)
        {
            return ServiceResult<Book>.Failure(ErrorStatus.Validation, "null_entery");
        }
        var bookExists = _bookRepository.BookExists(newBook.BookName, newBook.AuthorName);
        if (bookExists)
        {
            return ServiceResult<Book>.Failure(ErrorStatus.Conflict, "book_already_exists", "This book already exists");
        }

        var bookIsDeleted = _bookRepository.IsDeleted(newBook.BookName, newBook.AuthorName);
        if (bookIsDeleted)
        {
            return ServiceResult<Book>.Failure(ErrorStatus.Conflict, "book_is_deleted", "this book is deleted, you should restore it. ");
        }

        var book = new Book
        {
            BookName = newBook.BookName,
            AuthorName = newBook.AuthorName,
            PublishedDate = newBook.PublishedDate,
            IsDeleted = false
        };
        _bookRepository.Add(book);
        _bookRepository.SaveChanges();
        return ServiceResult<Book>.Ok(book, "Book saved successfully. ");
    }
    public ServiceResult Delete(int id)
    {
        if (id < 0)
        {
            return ServiceResult.Failure(ErrorStatus.Validation, "invalid_id", "id is not validate, enter a validate number. ");
        }
        var book = _bookRepository.GetNotDeletedById(id);
        if (book == null)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound, "book_not_found", "Book does not exist. ");
        }
        book.IsDeleted = true;
        _bookRepository.Update(book);
        _bookRepository.SaveChanges();
        return ServiceResult.Ok("Book deleted successfuly");
    }
    public ServiceResult DeleteAll()
    {
        var allBooks = _bookRepository.GetAllNotDeleted();
        if (allBooks.Count == 0)
        {
            return ServiceResult.Ok("there is no book to be deleted");
        }

        foreach (var book in allBooks)
        {
            book.IsDeleted = true;
        }
        _bookRepository.Update(allBooks);
        _bookRepository.SaveChanges();
        return ServiceResult.Ok();
    }
    public ServiceResult<List<ResponseBookDto>> GetAll()
    {
        var books = _bookRepository.GetAll();
        if (books.Count == 0)
        {
            return ServiceResult<List<ResponseBookDto>>.Failure(ErrorStatus.NotFound, "no_active_books", "No book was found! ");
        }
        var allBooks = books.Select(b => new ResponseBookDto
        {
            BookName = b.BookName,
            AuthorName = b.AuthorName,
            PublishedDate = b.PublishedDate,
        }).ToList();
        return ServiceResult<List<ResponseBookDto>>.Ok(allBooks);
    }
    public ServiceResult<ResponseBookDto> GetById(int id)
    {
        if (id < 0)
        {
            return ServiceResult<ResponseBookDto>.Failure(ErrorStatus.Validation, "invalid_id", "Enter a valid number! ");
        }
        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return ServiceResult<ResponseBookDto>.Failure(ErrorStatus.NotFound, "book_not_exist", "No book was found! ");
        }
        if (book.IsDeleted)
        {
            return ServiceResult<ResponseBookDto>.Failure(ErrorStatus.Conflict, "user_deleted");
        }
        return ServiceResult<ResponseBookDto>.Ok(new ResponseBookDto
        {
            BookName = book.BookName,
            AuthorName = book.AuthorName,
            PublishedDate = book.PublishedDate,
        });
    }
    public ServiceResult<List<ResponseBookDto>> Search(string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return ServiceResult<List<ResponseBookDto>>.Failure(ErrorStatus.Validation, "empty_search_query", "Please enter something to search... ");
        }
        var searchResult = _bookRepository.SearchByQuery(q);
        if (searchResult.Count == 0)
        {
            return ServiceResult<List<ResponseBookDto>>.Failure(ErrorStatus.NotFound, "book_not_found", "No book was found! ");
        }
        var books = searchResult.Select(b => new ResponseBookDto
        {
            BookName = b.BookName,
            AuthorName = b.AuthorName,
            PublishedDate = b.PublishedDate,
        }).ToList();
        return ServiceResult<List<ResponseBookDto>>.Ok(books);
    }
    public ServiceResult<Book> Update(int id, AddBookDto updateBook)
    {
        if (id < 0)
        {
            return ServiceResult<Book>.Failure(ErrorStatus.Validation, "invalid_book_id", "id is not valid, enter a valid number");
        }
        if (updateBook == null)
        {
            return ServiceResult<Book>.Failure(ErrorStatus.Validation, "invalid_entery");
        }

        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return ServiceResult<Book>.Failure(ErrorStatus.NotFound, "book_not_found", "this book does not exist");
        }

        var bookExists = _bookRepository.BookExists(updateBook.BookName, updateBook.AuthorName, id);
        if (bookExists)
        {
            return ServiceResult<Book>.Failure(ErrorStatus.Conflict, "book_already_exists", "this book already exists");
        }

        book.BookName = updateBook.BookName;
        book.AuthorName = updateBook.AuthorName;
        book.PublishedDate = updateBook.PublishedDate;
        _bookRepository.Update(book);
        _bookRepository.SaveChanges();
        return ServiceResult<Book>.Ok(book, "book updated successfully. ");
    }
    public ServiceResult RestoreById(int id)
    {
        var deletedBook = _bookRepository.GetById(id);
        if (deletedBook == null)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound, "book_not_exist", "this book doesn't exist ");
        }
        if (deletedBook.IsDeleted )
        {
            return ServiceResult.Failure(ErrorStatus.Conflict, "book_");
        }
        deletedBook.IsDeleted = false;
        _bookRepository.Update(deletedBook);
        _bookRepository.SaveChanges();
        return ServiceResult.Ok("the book restored successfuly. ");
    }
    public ServiceResult RestoreByBookInfo(string bookName, string authorName)
    {
        var deletedBook = _bookRepository.GetDeletedByBookInfo(bookName, authorName);
        if (deletedBook == null)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound, "deleted_book_not_found", "the book is not found among deleteds");
        }
        deletedBook.IsDeleted = false;
        _bookRepository.Update(deletedBook);
        _bookRepository.SaveChanges();
        return ServiceResult.Ok("book deleted successfuly. ");
    }
}
