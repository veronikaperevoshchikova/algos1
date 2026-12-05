using System;
using Common;

namespace CursorList
{
    // открытый класс Position - абстракция позиции
    public class Position
    {
        public int Index { get; }
        
        public Position(int index)
        {
            Index = index;
        }
    }

    public struct CursorNode<T>
    {
        public T Data { get; set; }
        public int Next { get; set; }

        public CursorNode(T data)
        {
            Data = data;
            Next = -1;
        }
    }

    public class List<T>
    {
        private const int MAX_SIZE = 1000;
        private static CursorNode<T>[] _storage;
        private static int _freeHead;
        private int _head;

        static List()
        {
            _storage = new CursorNode<T>[MAX_SIZE];
            for (int i = 0; i < MAX_SIZE - 1; i++)
            {
                _storage[i] = new CursorNode<T>(default(T));
                _storage[i].Next = i + 1;
            }
            _storage[MAX_SIZE - 1] = new CursorNode<T>(default(T));
            _storage[MAX_SIZE - 1].Next = -1;
            _freeHead = 0;
        }

        public List()
        {
            _head = -1;
        }

        public Position End()
        {
            return new Position(-1);
        }

        public Position First()
        {
            return new Position(_head);
        }

        public bool IsEmpty()
        {
            return _head == -1;
        }

        // поиск последнего элемента
        private int FindLastIndex()
        {
            if (_head == -1) return -1;
            
            int current = _head;
            while (_storage[current].Next != -1)
            {
                current = _storage[current].Next;
            }
            return current;
        }

        // поиск предыдущего элемента
        private int FindPrev(int index)
        {
            if (_head == -1 || index == _head) return -1;
            
            int current = _head;
            while (current != -1 && _storage[current].Next != index)
            {
                current = _storage[current].Next;
            }
            return current;
        }

        private int AllocateNode(T data)
        {
            if (_freeHead == -1)
                throw new InvalidOperationException("Нет памяти");

            int newNode = _freeHead;
            _freeHead = _storage[_freeHead].Next;
            _storage[newNode] = new CursorNode<T>(data);
            return newNode;
        }

        private void FreeNode(int index)
        {
            _storage[index].Data = default(T);
            _storage[index].Next = _freeHead;
            _freeHead = index;
        }

        private bool IsPositionExists(int p)
        {
            if (p == _head) return true;

            int current = _head;
            while (current != -1)
            {
                if (current == p) return true;
                current = _storage[current].Next;
            }
            return false;
        }

        // Insert - вставка после позиции p
        // 1. проверка p == End() → вставка в конец
        // 2. если p == голова → вставка после головы (возращаем полицию предыдущего)
        // 3. проверка существования позиции
        // 4. вставка элемента
        public void Insert(T x, Position p)
        {
            int newNode = AllocateNode(x);
            int targetIndex = p.Index;

            // случай: список пуст
            if (_head == -1)
            {
                _head = newNode;
                _storage[newNode].Next = -1;
                return;
            }

            // случай: p == End() (вставка в конец)
            if (targetIndex == -1)
            {
                int last = FindLastIndex();
                _storage[last].Next = newNode;
                _storage[newNode].Next = -1;
                return;
            }

            // проверка существования позиции
            if (!IsPositionExists(targetIndex))
                throw new ArgumentException("Позиция не существует");

            // вставка после существующей позиции
            int nextNode = _storage[targetIndex].Next;
            _storage[newNode].Next = nextNode;
            _storage[targetIndex].Next = newNode;
        }

        // Delete - удаление элемента
        public void Delete(Position p)
        {
            
            int targetIndex = p.Index;

            // случай: единственный элемент
            if (_head == targetIndex && _storage[_head].Next == -1)
            {
                FreeNode(_head);
                _head = -1;
                return;
            }

            // случай: удаление головы
            if (targetIndex == _head)
            {
                int newHead = _storage[_head].Next;
                FreeNode(_head);
                _head = newHead;
                return;
            }

            // случай: удаление из середины или конца
            int prev = FindPrev(targetIndex);
            if (prev != -1)
            {
                _storage[prev].Next = _storage[targetIndex].Next;
                FreeNode(targetIndex);
            }
        }

        public Position Locate(T x)
        {
            int current = _head;
            while (current != -1)
            {
                if (System.Collections.Generic.EqualityComparer<T>.Default.Equals(_storage[current].Data, x))
                    return new Position(current);
                current = _storage[current].Next;
            }
            return End();
        }

        public T Retrieve(Position p)
        {
            if (p.Index == -1)
                throw new InvalidOperationException("Нельзя получить из End()");

            if (!IsPositionExists(p.Index))
                throw new ArgumentException("Позиция не существует");

            return _storage[p.Index].Data;
        }

        public Position Next(Position p)
        {
        
            if (p == null || p.Index == -1)
                return null;  
            
            if (!IsPositionExists(p.Index))
                throw new ArgumentException("Позиция не существует");

            int nextIndex = _storage[p.Index].Next;
            if (nextIndex == -1) return null;
            return new Position(nextIndex);
        }

        public Position Makenull()
        {
            int current = _head;
            while (current != -1)
            {
                int next = _storage[current].Next;
                FreeNode(current);
                current = next;
            }
            _head = -1;
            return End();
        }

        public void PrintList()
        {
            if (_head == -1)
            {
                Console.WriteLine("Список пуст");
                return;
            }

            int position = 1;
            int current = _head;
            while (current != -1)
            {
                Console.WriteLine($"Позиция {position}: {_storage[current].Data}");
                current = _storage[current].Next;
                position++;
            }
        }

    }
}
// убрать наследования
// сделать открытый класс позиции (position обматвает число в другом адресс эл-та списка) без вспомогательных методов 
// insert должен включать в себя insert to tail а не отдельный метод (если отедельный то закрытй )
// position только через метод и может содержать только ссылку на null


// инсерт возращает предыдущюю(следующий можно получить по некст)

// инсерт
//1. проверка что p=после последнего (внутри метода вызвать метод который ищет конец списка)
//2. если p == голова - тогда вставляем после головы (голова не меняет положения)
//3. вызываем найти позицию (должен предыдущюю)
//4. если такая позиция есть - вставляем эленмент 
// + выстроить так же удаление
//  while (_storage[current].Next != -1) - присваем current next а не обращаемся к нему (метод FindLast)