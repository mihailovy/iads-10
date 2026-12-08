
# Стек
stack = []


# Добавяне на елемент в стека
def push(value):
    stack.append(value)


# Изваждане на елемент от стека
def pop():
    if not stack:
        print("Стекът е празен!")
        return None

    return stack.pop()


# Преглеждане на последния елемент
def peek():
    if not stack:
        print("Стекът е празен!")
        return None

    return stack[-1]


# Пример за използване
push(101)
push(505)
push(403)
push(-67)
push(108)

print("Последен елемент:", peek())

print("Изваден:", pop())
print("Изваден:", pop())

print("Последен елемент:", peek())
