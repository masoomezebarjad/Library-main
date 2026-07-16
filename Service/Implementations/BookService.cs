using Library.Dtos;
using Library.Models;
using Library.Repository.Interfaces;
using Library.Service.Interfaces;
using Library.Service.Results;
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
        var bookExists = _bookRepository.BookExists(newBook.BookName, newBook.AuthorName);
        if (bookExists)
        {
            return ServiceResult<Book>.Failure(ErrorStatus.Conflict, "This book already exists");
        }
        var book = new Book
        {
            BookName = newBook.BookName,
            AuthorName = newBook.AuthorName,
            PublishedDate = newBook.PublishedDate,
            IsExist = true
        };
        _bookRepository.Add(book);
        _bookRepository.SaveChanges();
        return ServiceResult<Book>.Ok(book,"Book saved successfuly. ");

    }

    public ServiceResult Delete(int id)
    {
        if (id < 0)
        {
            return ServiceResult.Failure(ErrorStatus.Validation, "id is not validate, enter a validate number. ");
        }
        var result = _bookRepository.GetById(id);
        if (result == null)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound,"Book does not exist. ");
        }
        _bookRepository.SaveChanges();
        return ServiceResult.Ok("Book deleted successfuly");
    }

    public ServiceResult<int> DeleteAll()
    {
        var deletedNums = _bookRepository.DeleteAll();
        return ServiceResult<int>.Ok(deletedNums);
    }

    public ServiceResult<List<ResponseBookDto>> GetAll()
    {
        var books = _bookRepository.GetAll();
        if (books.Count == 0)
        {
            return ServiceResult<List<ResponseBookDto>>.Failure(ErrorStatus.NotFound, "No book was found! ");
        }
        var allBooks = books.Select(b => new ResponseBookDto
        {
            BookName = b.BookName,
            AuthorName = b.AuthorName,
            PublishedDate = b.PublishedDate,
            IsExist = b.IsExist 
        }).ToList();
        return ServiceResult<List<ResponseBookDto>>.Ok(allBooks);
    }

    public ServiceResult<ResponseBookDto> GetById(int id)
    {
        if (id < 0)
        {
            return ServiceResult<ResponseBookDto>.Failure(ErrorStatus.Validation, "Enter a validate number! ");
        }
        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return ServiceResult<ResponseBookDto>.Failure(ErrorStatus.NotFound,"No book was found! ");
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
            return ServiceResult<List<ResponseBookDto>>.Failure(ErrorStatus.Validation,"Please enter something to search... ");
        }
        var searchResult = _bookRepository.SearchByQuery(q);
        if (searchResult.Count == 0)
        {
            return ServiceResult<List<ResponseBookDto>>.Failure(ErrorStatus.NotFound, "No book was found! ");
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
            return ServiceResult<Book>.Failure(ErrorStatus.Validation, "id is not validate, enter a validate number");
        }
        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            return ServiceResult<Book>.Failure(ErrorStatus.NotFound,"this book does not exist");
        }
        var isExist = _bookRepository.BookExists(updateBook.BookName, updateBook.AuthorName, id);
        if (isExist)
        {
            return ServiceResult<Book>.Failure(ErrorStatus.Conflict,"this book already exists");
        }
        book.BookName = updateBook.BookName;
        book.AuthorName = updateBook.AuthorName;
        book.PublishedDate = updateBook.PublishedDate;
        _bookRepository.Update(book);
        _bookRepository.SaveChanges();
        return ServiceResult<Book>.Ok(book,"book updated successfuly. ");
    }
}
