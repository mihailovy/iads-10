
# Зациклена опашка
SIZE = 5

queue = [0] * SIZE

front = 0
rear = 0
count = 0


# Добавяне на елемент
def enqueue(value):
    global rear, count

    if count == SIZE:
        print("Опашката е пълна!")
        return

    queue[rear] = value
    rear = (rear + 1) % SIZE
    count += 1


# Изваждане на елемент
def dequeue():
    global front, count

    if count == 0:
        print("Опашката е празна!")
        return None

    value = queue[front]
    front = (front + 1) % SIZE
    count -= 1

    return value


# Преглеждане на първия елемент
def peek():
    if count == 0:
        print("Опашката е празна!")
        return None

    return queue[front]


# Пример за използване
enqueue(101)
enqueue(202)
enqueue(303)
enqueue(404)
enqueue(505)

print("Първи елемент:", peek())

print("Изваден:", dequeue())
print("Изваден:", dequeue())

enqueue(606)
enqueue(707)

print("Първи елемент:", peek())
