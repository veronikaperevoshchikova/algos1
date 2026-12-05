using System;
using Common;

// пространство имен 1: двусвязный список (на ссылках)
namespace DoubleLinkedList
{
    // открытый класс Position 
    // position оборачивает ссылку на узел в другом адресе элемента списка
    public class Position
    {
        // ссылка на внутренний узел списка
        public object Reference { get; }
        
        // конструктор создаёт объект позиции, сохраняет ссылку на узел
        public Position(object reference)
        {
            Reference = reference;
        }
    }

    // класс List<T> - реализация атд список
    public class List<T>
    {
        // внутренний класс Node - узел двусвязного списка
        // пользователь никогда не видит этот класс
        private class Node
        {
            public T Data { get; set; }
            public Node Next { get; set; }
            public Node Prev { get; set; }

            public Node(T data)
            {
                Data = data;
                Next = null;
                Prev = null;
            }
        }

        // поля: _head (Node), _tail (Node)
        // поля _count нет - длина не хранится
        private Node _head;
        private Node _tail;

        // конструктор List() - _head = null, _tail = null
        public List()
        {
            _head = null;
            _tail = null;
        }

        // метод End() - возвращает null (маркер конца)
        // позиция после последнего элемента
        public Position End()
        {
            return null;
        }

        // метод First() - возвращает позицию первого элемента
        // если список пуст, возвращает End()
        public Position First()
        {
            return new Position(_head);
        }

        // метод Last() - возвращает позицию последнего элемента
        // если список пуст, возвращает End()
        public Position Last()
        {
            return new Position(_tail);
        }

        // метод IsEmpty() - возвращает true если список пуст
        public bool IsEmpty()
        {
            return _head == null;
        }

        // закрытый метод IsPositionExists(Node p) - без проверки p == null
        // проверяет, принадлежит ли узел данному списку
        //   - если p == _head или p == _tail -> true
        //   - иначе обход списка в поиске p
        private bool IsPositionExists(Node p)
        {
            if (p == _head || p == _tail)
                return true;

            Node current = _head;
            while (current != null)
            {
                if (current == p)
                    return true;
                current = current.Next;
            }
            return false;
        }

        // метод Insert(T x, Position p) - вставка после позиции p
        // insert должен включать в себя insert to tail а не отдельный метод
        // проверка: если p != null и позиция не существует -> исключение
        // случай 1: список пуст -> _head = _tail = newNode
        // случай 2: p == null (вставка в конец) -> вставка в конец
        // случай 3: p == _tail (вставка после последнего) -> вставка в конец
        // случай 4: вставка после существующей позиции -> вставляем между p и p.Next
        // случай 5: несуществующая позиция -> исключение (обработано проверкой)
        public void Insert(T x, Position p)
        {
            // Если p == null (End()) - вставка в конец
            if (p == null)
            {
                // случай 1: список пуст
                if (_head == null)
                {
                    _head = new Node(x);
                    _tail = _head;
                    return;
                }

                // случай 2: список не пуст - вставка в конец
                Node newNode = new Node(x);
                _tail.Next = newNode;
                newNode.Prev = _tail;
                _tail = newNode;
                return;
            }

            // Получаем целевой узел из позиции
            Node targetNode = p.Reference as Node;

            // проверка существования позиции (если p != null)
            if (targetNode == null || !IsPositionExists(targetNode))
                throw new ArgumentException("Позиция не существует");

            // вставка после целевого узла
            Node insertNode = new Node(x);

            // случай 3: вставка после последнего (p == _tail)
            if (targetNode == _tail)
            {
                _tail.Next = insertNode;
                insertNode.Prev = _tail;
                _tail = insertNode;
                return;
            }

            // случай 4: вставка в середину (или после головы)
            Node nextNode = targetNode.Next;
            insertNode.Next = nextNode;
            insertNode.Prev = targetNode;
            nextNode.Prev = insertNode;
            targetNode.Next = insertNode;
        }

        // метод Locate(T x) - поиск первого вхождения
        // обход списка от _head, сравнение через Equals
        // возвращает позицию или End()
        public Position Locate(T x)
        {
            Node current = _head;
            while (current != null)
            {
                if (System.Collections.Generic.EqualityComparer<T>.Default.Equals(current.Data, x))
                    return new Position(current);
                current = current.Next;
            }
            return null;
        }

        // метод Retrieve(Position p) - получение данных
        // проверка: если p == null -> исключение
        // проверка: если позиция не существует -> исключение
        // возвращает данные из узла
        public T Retrieve(Position p)
        {
            if (p == null)
                throw new InvalidOperationException("Нельзя получить из End()");

            Node targetNode = p.Reference as Node;

            if (!IsPositionExists(targetNode))
                throw new ArgumentException("Позиция не существует");

            return targetNode.Data;
        }

        // метод Delete(Position p) - удаление элемента
        // проверка: если _head == null -> исключение "список пуст"
        // проверка: если p == null -> исключение "нельзя удалить end()"
        // 
        // случай 1: единственный элемент (_head == _tail)
        //   - _head = _tail = null
        //   - возврат
        // 
        // проверка: если !IsPositionExists(p) -> исключение (вызывается после проверки на единственный элемент)
        // 
        // случай 2: удаление первого (p == _head)
        //   - _head = _head.Next
        //   - _head.Prev = null
        // 
        // случай 3: удаление последнего (p == _tail)
        //   - _tail = _tail.Prev
        //   - _tail.Next = null
        // 
        // случай 4: удаление из середины
        //   - связываем p.Prev и p.Next
        public void Delete(Position p)
        {
            // проверка: список пуст
            if (_head == null)
                throw new InvalidOperationException("Список пуст");

            // проверка: p == End()
            if (p == null)
                throw new ArgumentException("Нельзя удалить End()");

            Node targetNode = p.Reference as Node;

            // случай 1: единственный элемент
            if (_head == _tail)
            {
                _head = null;
                _tail = null;
                return;
            }

            // проверка существования позиции (после проверки на единственный элемент)
            if (!IsPositionExists(targetNode))
                throw new ArgumentException("Позиция не существует");

            // случай 2: удаление головы
            if (targetNode == _head)
            {
                _head = _head.Next;
                if (_head != null) _head.Prev = null;
                return;
            }

            // случай 3: удаление хвоста
            if (targetNode == _tail)
            {
                _tail = _tail.Prev;
                if (_tail != null) _tail.Next = null;
                return;
            }

            // случай 4: удаление из середины
            targetNode.Prev.Next = targetNode.Next;
            targetNode.Next.Prev = targetNode.Prev;
        }

        // метод Next(Position p) - следующая позиция
        // проверка: если p == null -> исключение
        // проверка: если !IsPositionExists(p) -> исключение
        // если p == _tail -> возвращает End()
        // иначе возвращает позицию следующего узла
        public Position Next(Position p)
        {
            if (p == null)
                throw new InvalidOperationException("У End() нет следующего");

            Node targetNode = p.Reference as Node;

            if (!IsPositionExists(targetNode))
                throw new ArgumentException("Позиция не существует");

            if (targetNode == _tail)
                return null;

            return new Position(targetNode.Next);
        }

        // метод Previous(Position p) - предыдущая позиция
        // проверка: если p == null -> исключение
        // проверка: если !IsPositionExists(p) -> исключение
        // проверка: если p == _head -> исключение "у первого нет предыдущего"
        // возвращает позицию предыдущего узла
        public Position Previous(Position p)
        {
            if (p == null)
                throw new InvalidOperationException("У End() нет предыдущего");

            Node targetNode = p.Reference as Node;

            if (!IsPositionExists(targetNode))
                throw new ArgumentException("Позиция не существует");

            if (targetNode == _head)
                throw new InvalidOperationException("У первого нет предыдущего");

            return new Position(targetNode.Prev);
        }

        // метод Makenull() - очистка списка
        // _head = null, _tail = null
        // возвращает End()
        public Position Makenull()
        {
            _head = null;
            _tail = null;
            return null;
        }

        // метод PrintList() - вывод списка
        // если пуст -> "список пуст"
        // иначе обход от _head до null с выводом позиции и значения
        public void PrintList()
        {
            if (_head == null)
            {
                Console.WriteLine("Список пуст");
                return;
            }

            int position = 1;
            Node current = _head;
            while (current != null)
            {
                Console.WriteLine($"Позиция {position}: {current.Data}");
                current = current.Next;
                position++;
            }
        }

        // метод FindLast() - поиск последнего элемента
        // возвращает позицию последнего элемента или End()
        public Position FindLast()
        {
            if (_tail == null) return null;
            return new Position(_tail);
        }
    }
}