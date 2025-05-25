package com.aegis.exceptions;

import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;

@RestControllerAdvice  // Аннотация для глобальной обработки исключений
public class GlobalExceptionHandler {

    @ExceptionHandler(ResourceNotFoundException.class)  // Обработка ResourceNotFoundException
    public ResponseEntity<String> handleResourceNotFoundException(ResourceNotFoundException ex) {
        // Ответ с сообщением и кодом ошибки 404
        return new ResponseEntity<>(ex.getMessage(), HttpStatus.NOT_FOUND);
    }

    @ExceptionHandler(Exception.class)  // Общая обработка всех других исключений
    public ResponseEntity<String> handleGenericException(Exception ex) {
        // Ответ с сообщением об ошибке и кодом ошибки 500
        return new ResponseEntity<>("An error occurred: " + ex.getMessage(), HttpStatus.INTERNAL_SERVER_ERROR);
    }
}