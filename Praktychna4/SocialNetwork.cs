using System;
using System.Collections.Generic;

struct Comment
{
    public string AuthorNickname;
    public string Text;

    public Comment(string authorNickname, string text)
    {
        AuthorNickname = authorNickname;
        Text = text;
    }
}

class Post
{
    public DateTime CreatedAt;
    public string Text;
    public int Likes;
    public List<Comment> Comments = new List<Comment>();

    public Post(DateTime createdAt, string text)
    {
        CreatedAt = createdAt;
        Text = text;
    }

    public void Print()
    {
        Console.WriteLine("Дата: " + CreatedAt.ToString("dd.MM.yyyy HH:mm"));
        Console.WriteLine("Текст: " + Text);
        Console.WriteLine("Лайків: " + Likes);

        if (Comments.Count == 0)
        {
            Console.WriteLine("Коментарів немає");
        }
        else
        {
            Console.WriteLine("Коментарі:");
            foreach (Comment comment in Comments)
            {
                Console.WriteLine("  " + comment.AuthorNickname + ": " + comment.Text);
            }
        }
    }
}

class User
{
    public string Name;
    public string Email;
    public string Nickname;
    public List<Post> Posts = new List<Post>();

    public User(string name, string email, string nickname)
    {
        Name = name;
        Email = email;
        Nickname = nickname;
    }

    public void CreatePost(string text)
    {
        Posts.Add(new Post(DateTime.Now, text));
    }

    public bool DeletePost(int index)
    {
        if (index < 0 || index >= Posts.Count)
        {
            return false;
        }

        Posts.RemoveAt(index);
        return true;
    }

    public void PrintLastPosts(int count)
    {
        if (Posts.Count == 0)
        {
            Console.WriteLine("У користувача немає постів");
            return;
        }

        int shown = 0;

        for (int i = Posts.Count - 1; i >= 0 && shown < count; i--)
        {
            Console.WriteLine("--- Пост №" + (i + 1) + " ---");
            Posts[i].Print();
            shown++;
        }
    }
}

class SocialNetwork
{
    private List<User> users = new List<User>();

    public SocialNetwork()
    {
        User oleh = new User("Олег Коваленко", "oleh@example.com", "@oleh_k");
        User maria = new User("Марія Шевченко", "maria@example.com", "@maria_sh");
        User andrii = new User("Андрій Бондар", "andrii@example.com", "@andrii_b");

        users.Add(oleh);
        users.Add(maria);
        users.Add(andrii);

        AddSeedPost(maria, 1, "Почала вивчати C#", 4);
        AddSeedPost(maria, 3, "Сьогодні чудова погода", 7);
        AddSeedPost(maria, 5, "Ходили в похід у Карпати", 15);
        AddSeedPost(maria, 8, "Прочитала нову книжку", 3);
        AddSeedPost(maria, 12, "Здала залік з програмування", 20);
        AddSeedPost(maria, 15, "Готуюсь до сесії", 6);
        AddSeedPost(maria, 18, "Нарешті вихідні!", 9);

        AddSeedPost(oleh, 2, "Купив новий ноутбук", 11);
        AddSeedPost(oleh, 10, "Граю в шахи", 5);

        AddSeedPost(andrii, 4, "Перший день на новій роботі", 13);

        maria.Posts[6].Comments.Add(new Comment("@oleh_k", "Гарних вихідних!"));
        maria.Posts[4].Comments.Add(new Comment("@andrii_b", "Вітаю!"));
    }

    private void AddSeedPost(User owner, int day, string text, int likes)
    {
        Post post = new Post(new DateTime(2026, 11, day, 12, 0, 0), text);
        post.Likes = likes;
        owner.Posts.Add(post);
    }

    private User ChooseUser(User exclude, string title)
    {
        List<User> candidates = new List<User>();

        foreach (User user in users)
        {
            if (user != exclude)
            {
                candidates.Add(user);
            }
        }

        Console.WriteLine(title);

        for (int i = 0; i < candidates.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + candidates[i].Name + " (" + candidates[i].Nickname +
                              "), постів: " + candidates[i].Posts.Count);
        }

        int number = Input.ReadInt("Номер: ", 1, candidates.Count);
        return candidates[number - 1];
    }

    private void PrintPostList(User owner)
    {
        for (int i = 0; i < owner.Posts.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + owner.Posts[i].CreatedAt.ToString("dd.MM.yyyy HH:mm") +
                              " - " + owner.Posts[i].Text);
        }
    }

    private Post ChoosePost(User owner)
    {
        if (owner.Posts.Count == 0)
        {
            Console.WriteLine("У користувача немає постів");
            return null;
        }

        PrintPostList(owner);
        int number = Input.ReadInt("Номер поста: ", 1, owner.Posts.Count);
        return owner.Posts[number - 1];
    }

    private void ShowLastPosts(User current)
    {
        User other = ChooseUser(current, "Чиї пости показати?");
        Console.WriteLine();
        other.PrintLastPosts(5);
    }

    private void LikePost(User current)
    {
        User other = ChooseUser(current, "Пост якого користувача лайкнути?");
        Post post = ChoosePost(other);

        if (post == null)
        {
            return;
        }

        post.Likes++;
        Console.WriteLine("Ви поставили лайк. Лайків: " + post.Likes);
    }

    private void CommentPost(User current)
    {
        User other = ChooseUser(current, "Пост якого користувача прокоментувати?");
        Post post = ChoosePost(other);

        if (post == null)
        {
            return;
        }

        string text = Input.ReadText("Ваш коментар: ");
        post.Comments.Add(new Comment(current.Nickname, text));
        Console.WriteLine("Коментар додано");
    }

    private void CreatePost(User current)
    {
        string text = Input.ReadText("Текст нового поста: ");
        current.CreatePost(text);
        Console.WriteLine("Пост створено");
    }

    private void DeletePost(User current)
    {
        if (current.Posts.Count == 0)
        {
            Console.WriteLine("У вас немає постів");
            return;
        }

        PrintPostList(current);
        int number = Input.ReadInt("Номер поста для видалення: ", 1, current.Posts.Count);

        if (current.DeletePost(number - 1))
        {
            Console.WriteLine("Пост видалено");
        }
    }

    public void Run()
    {
        User current = ChooseUser(null, "Оберіть користувача, від імені якого ви діятимете:");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Поточний користувач: " + current.Name + " (" + current.Nickname + ")");
            Console.WriteLine("1. Переглянути останні 5 постів іншого користувача");
            Console.WriteLine("2. Поставити лайк");
            Console.WriteLine("3. Написати коментар");
            Console.WriteLine("4. Створити пост");
            Console.WriteLine("5. Видалити свій пост");
            Console.WriteLine("6. Змінити користувача");
            Console.WriteLine("0. Назад");

            int choice = Input.ReadInt("Оберіть дію: ", 0, 6);

            switch (choice)
            {
                case 1:
                    ShowLastPosts(current);
                    break;
                case 2:
                    LikePost(current);
                    break;
                case 3:
                    CommentPost(current);
                    break;
                case 4:
                    CreatePost(current);
                    break;
                case 5:
                    DeletePost(current);
                    break;
                case 6:
                    current = ChooseUser(null, "Оберіть користувача:");
                    break;
                case 0:
                    return;
            }
        }
    }
}