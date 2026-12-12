using System;
using System.IO;
using System.Globalization;

namespace gym2
{
    // ============ بيانات العضو (اتضاف لها الهدف والكوتش) ============
    class Member
    {
        public int Id;
        public string Name;
        public string Phone;
        public int PlanIndex;       // رقم الباقة
        public int GoalIndex;       // رقم الهدف
        public bool HasCoach;       // true لو مشترك مع كوتش برايفت
        public int CoachIndex;      // رقم الكوتش (-1 لو مفيش)
        public DateTime StartDate;

        public Member(int id, string name, string phone, int planIndex,
                      int goalIndex, bool hasCoach, int coachIndex)
        {
            Id = id;
            Name = name;
            Phone = phone;
            PlanIndex = planIndex;
            GoalIndex = goalIndex;
            HasCoach = hasCoach;
            CoachIndex = coachIndex;
            StartDate = DateTime.Now;
        }

        // تاريخ نهاية الاشتراك
        public DateTime EndDate()
        {
            return StartDate.AddMonths(Gym.PlanMonths[PlanIndex]);
        }

        // السعر الكلي = سعر الباقة + (سعر الكوتش × عدد شهور الباقة)
        public double TotalPrice()
        {
            double total = Gym.PlanPrices[PlanIndex];
            if (HasCoach)
                total += Gym.CoachFeePerMonth * Gym.PlanMonths[PlanIndex];
            return total;
        }

        // الكود التسلسلي: GYM-0001, GYM-0002 ...
        public string Code()
        {
            return "GYM-" + Id.ToString("D4");
        }

        // الأيام المتبقية على انتهاء الاشتراك (ممكن تكون سالبة لو انتهى)
        public int DaysLeft()
        {
            return (int)Math.Ceiling((EndDate() - DateTime.Now).TotalDays);
        }

        // تجديد الاشتراك: الاشتراك الجديد بيبدأ من تاريخ الانتهاء الحالي
        // (لو لسه شغال) أو من النهاردة (لو انتهى)
        public void Renew(int newPlanIndex)
        {
            DateTime end = EndDate();
            if (end > DateTime.Now)
                StartDate = end;
            else
                StartDate = DateTime.Now;

            PlanIndex = newPlanIndex;
        }
    }

    // ============ الحلقة ============
    class Node
    {
        public Member Data;
        public Node Next;

        public Node(Member data)
        {
            Data = data;
            Next = null;
        }
    }

    // ============ Singly Linked List ============
    class MemberList
    {
        private Node head;
        private Node tail;
        private int count;

        public MemberList()
        {
            head = null;
            tail = null;
            count = 0;
        }

        public Node Head { get { return head; } }
        public int Count { get { return count; } }

        public bool IsEmpty()
        {
            return head == null;
        }

        // إضافة في الآخر - O(1)
        public void AddLast(Member m)
        {
            Node newNode = new Node(m);
            if (head == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                tail = newNode;
            }
            count++;
        }

        // بحث بالرقم - O(n)
        public Node Find(int id)
        {
            Node cur = head;
            while (cur != null)
            {
                if (cur.Data.Id == id)
                    return cur;
                cur = cur.Next;
            }
            return null;
        }

        // بحث بالكود التسلسلي - O(n)
        public Node FindByCode(string code)
        {
            Node cur = head;
            while (cur != null)
            {
                if (string.Equals(cur.Data.Code(), code.Trim(),
                                  StringComparison.OrdinalIgnoreCase))
                    return cur;
                cur = cur.Next;
            }
            return null;
        }

        // ترتيب القائمة بالاسم (Bubble Sort) - O(n^2)
        // بنبدّل الـ Data بين الحلقات المتجاورة بدل ما نغيّر الروابط
        public void SortByName()
        {
            if (head == null || head.Next == null) return;   // فاضية أو عضو واحد

            bool swapped;
            do
            {
                swapped = false;
                Node cur = head;
                while (cur.Next != null)
                {
                    // لو الاسم اللي هنا "أكبر" من اللي بعده نبدّلهم
                    if (string.Compare(cur.Data.Name, cur.Next.Data.Name,
                                       StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        Member temp = cur.Data;
                        cur.Data = cur.Next.Data;
                        cur.Next.Data = temp;
                        swapped = true;
                    }
                    cur = cur.Next;
                }
            } while (swapped);   // نكرر لحد ما تعدي لفة كاملة من غير أي تبديل
        }

        // حذف - O(n)
        public bool Delete(int id)
        {
            if (head == null) return false;

            if (head.Data.Id == id)
            {
                head = head.Next;
                if (head == null) tail = null;
                count--;
                return true;
            }

            Node prev = head;
            Node cur = head.Next;
            while (cur != null)
            {
                if (cur.Data.Id == id)
                {
                    prev.Next = cur.Next;
                    if (cur == tail) tail = prev;
                    count--;
                    return true;
                }
                prev = cur;
                cur = cur.Next;
            }
            return false;
        }
    }

    // ============ Stack (LIFO) بنبنيه فوق الـ Node ============
    // آخر عضو بيدخل هو أول عضو بيخرج
    class MemberStack
    {
        private Node top;     // القمة: آخر عنصر اتضاف
        private int count;

        public MemberStack()
        {
            top = null;
            count = 0;
        }

        public int Count { get { return count; } }

        public bool IsEmpty()
        {
            return top == null;
        }

        // إضافة فوق القمة - O(1)
        public void Push(Member m)
        {
            Node newNode = new Node(m);
            newNode.Next = top;     // الجديدة تشاور على القمة القديمة
            top = newNode;          // الجديدة بقت هي القمة
            count++;
        }

        // شيل القمة وارجعها - O(1)
        public Member Pop()
        {
            if (top == null) return null;     // الـ Stack فاضي
            Member m = top.Data;
            top = top.Next;                   // القمة بقت اللي تحتها
            count--;
            return m;
        }

        // بص على القمة من غير ما تشيلها - O(1)
        public Member Peek()
        {
            if (top == null) return null;
            return top.Data;
        }
    }

    // ============ Queue (FIFO) بنبنيه فوق الـ Node ============
    // أول عضو بيدخل هو أول عضو بيخرج
    class MemberQueue
    {
        private Node front;   // أول واحد في الطابور
        private Node rear;    // آخر واحد في الطابور
        private int count;

        public MemberQueue()
        {
            front = null;
            rear = null;
            count = 0;
        }

        public Node Head { get { return front; } }
        public int Count { get { return count; } }

        public bool IsEmpty()
        {
            return front == null;
        }

        // دخول من الآخر - O(1)
        public void Enqueue(Member m)
        {
            Node newNode = new Node(m);
            if (rear == null)          // الطابور فاضي
            {
                front = newNode;
                rear = newNode;
            }
            else
            {
                rear.Next = newNode;
                rear = newNode;
            }
            count++;
        }

        // خروج من الأول - O(1)
        public Member Dequeue()
        {
            if (front == null) return null;
            Member m = front.Data;
            front = front.Next;
            if (front == null) rear = null;   // الطابور بقى فاضي
            count--;
            return m;
        }

        // بص على أول واحد من غير ما تشيله - O(1)
        public Member Peek()
        {
            if (front == null) return null;
            return front.Data;
        }

        // هل العضو في الطابور؟ - O(n)
        public bool Contains(int id)
        {
            Node cur = front;
            while (cur != null)
            {
                if (cur.Data.Id == id) return true;
                cur = cur.Next;
            }
            return false;
        }
    }

    // ============ كلاس رياضي (يوجا، زومبا...) ============
    class GymClass
    {
        public string Name;
        public string Time;
        public int Capacity;                                   // عدد الأماكن
        public MemberList Booked = new MemberList();           // المحجوزين (Linked List)
        public MemberQueue Waiting = new MemberQueue();        // قائمة الانتظار (Queue)

        public GymClass(string name, string time, int capacity)
        {
            Name = name;
            Time = time;
            Capacity = capacity;
        }

        public bool IsFull() { return Booked.Count >= Capacity; }
        public bool IsBooked(int id) { return Booked.Find(id) != null; }
        public bool IsWaiting(int id) { return Waiting.Contains(id); }

        // بيرجع 0 لو اتحجز، أو ترتيبه في الطابور لو الكلاس مليان
        public int Book(Member m)
        {
            if (!IsFull())
            {
                Booked.AddLast(m);
                return 0;
            }
            Waiting.Enqueue(m);
            return Waiting.Count;
        }

        // بيلغي الحجز، ولو في طابور بيدخّل أول واحد فيه مكانه
        // بيرجع العضو اللي اتنقل من الطابور (أو null)
        public Member Cancel(int id)
        {
            if (!Booked.Delete(id)) return null;

            if (!Waiting.IsEmpty())
            {
                Member next = Waiting.Dequeue();
                Booked.AddLast(next);
                return next;
            }
            return null;
        }
    }

    // ============ طلب تجديد: العضو + الباقة الجديدة ============
    class RenewalRequest
    {
        public Member Member;
        public int NewPlanIndex;

        public RenewalRequest(Member member, int newPlanIndex)
        {
            Member = member;
            NewPlanIndex = newPlanIndex;
        }
    }

    class RenewalNode
    {
        public RenewalRequest Data;
        public RenewalNode Next;

        public RenewalNode(RenewalRequest data)
        {
            Data = data;
            Next = null;
        }
    }

    // ============ طابور التجديد (FIFO) - أول طلب يدخل هو أول طلب يتنفذ ============
    class RenewalQueue
    {
        private RenewalNode front;
        private RenewalNode rear;
        private int count;

        public RenewalQueue()
        {
            front = null;
            rear = null;
            count = 0;
        }

        public int Count { get { return count; } }

        public bool IsEmpty()
        {
            return front == null;
        }

        // دخول من الآخر - O(1)
        public void Enqueue(RenewalRequest r)
        {
            RenewalNode newNode = new RenewalNode(r);
            if (rear == null)
            {
                front = newNode;
                rear = newNode;
            }
            else
            {
                rear.Next = newNode;
                rear = newNode;
            }
            count++;
        }

        // خروج من الأول - O(1)
        public RenewalRequest Dequeue()
        {
            if (front == null) return null;
            RenewalRequest r = front.Data;
            front = front.Next;
            if (front == null) rear = null;
            count--;
            return r;
        }

        // هل للعضو ده طلب منتظر؟ - O(n)
        public bool Contains(int memberId)
        {
            RenewalNode cur = front;
            while (cur != null)
            {
                if (cur.Data.Member.Id == memberId) return true;
                cur = cur.Next;
            }
            return false;
        }
    }

    // ============ بيانات الجيم الثابتة (static) ============
    // static class: مينفعش نعمل منها Object، وبنوصل لحاجاتها من أي شاشة
    static class Gym
    {
        // الأعضاء (القائمة المشتركة بين كل الشاشات)
        public static MemberList Members = new MemberList();
        public static int NextId = 1;

        // الأعضاء المحذوفين (عشان زرار Undo)
        public static MemberStack DeletedStack = new MemberStack();

        // طابور طلبات التجديد
        public static RenewalQueue Renewals = new RenewalQueue();

        // الكلاسات (كل كلاس له مكانين بس عشان نجرب الطابور بسهولة)
        public static GymClass[] Classes =
        {
            new GymClass("Yoga", "Sat 6 PM", 2),
            new GymClass("Zumba", "Sun 7 PM", 2),
            new GymClass("Boxing", "Mon 8 PM", 2)
        };

        // الباقات
        public static string[] PlanNames = { "Monthly", "Quarterly", "Yearly" };
        public static double[] PlanPrices = { 300, 800, 2500 };
        public static int[] PlanMonths = { 1, 3, 12 };

        // الكوتشات
        public static string[] Coaches = { "Coach Ahmed", "Coach Mona", "Coach Omar" };
        public static double CoachFeePerMonth = 400;

        // الأهداف
        public static string[] Goals =
        {
            "Lose weight",
            "Build muscle",
            "Improve fitness",
            "Get toned"
        };

        // جدول التمارين: كل هدف له جدول (نفس ترتيب مصفوفة الأهداف)
        public static string[] WorkoutPlans =
        {
            // 0 - Lose weight
            "Day 1: 30 min cardio + full body circuit\r\n" +
            "Day 2: 40 min treadmill intervals + abs\r\n" +
            "Day 3: Rest or light walking\r\n" +
            "Day 4: HIIT 25 min + legs\r\n" +
            "Day 5: Cycling 40 min + core\r\n" +
            "Day 6-7: Rest",

            // 1 - Build muscle
            "Day 1: Chest + Triceps\r\n" +
            "Day 2: Back + Biceps\r\n" +
            "Day 3: Legs\r\n" +
            "Day 4: Rest\r\n" +
            "Day 5: Shoulders + Abs\r\n" +
            "Day 6: Full body (light)\r\n" +
            "Day 7: Rest",

            // 2 - Improve fitness
            "Day 1: Running 20 min + bodyweight squats\r\n" +
            "Day 2: Push-ups, pull-ups, planks\r\n" +
            "Day 3: Rest\r\n" +
            "Day 4: Rowing 20 min + lunges\r\n" +
            "Day 5: Circuit training 30 min\r\n" +
            "Day 6-7: Rest or yoga",

            // 3 - Get toned
            "Day 1: Upper body (light weights, high reps)\r\n" +
            "Day 2: Lower body + glutes\r\n" +
            "Day 3: Cardio 30 min + abs\r\n" +
            "Day 4: Rest\r\n" +
            "Day 5: Full body circuit\r\n" +
            "Day 6: Pilates or yoga\r\n" +
            "Day 7: Rest"
        };

        // ---------- الحفظ والتحميل من ملف ----------
        // الملف بيتحفظ جنب ملف البرنامج (bin\Debug\members.txt)
        static string FilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "members.txt");

        // كل عضو في سطر، والحقول بينها |
        public static void Save()
        {
            try
            {
                string[] lines = new string[Members.Count];
                Node cur = Members.Head;
                int i = 0;
                while (cur != null)
                {
                    Member m = cur.Data;
                    lines[i] = m.Id + "|" + m.Name.Replace("|", " ") + "|" + m.Phone + "|" +
                               m.PlanIndex + "|" + m.GoalIndex + "|" + m.HasCoach + "|" +
                               m.CoachIndex + "|" +
                               m.StartDate.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    cur = cur.Next;
                    i++;
                }
                File.WriteAllLines(FilePath, lines);
            }
            catch (Exception)
            {
                // لو حصل خطأ في الحفظ البرنامج يكمل عادي
            }
        }

        // بتتنادى مرة واحدة أول ما البرنامج يفتح
        public static void Load()
        {
            if (!File.Exists(FilePath)) return;

            try
            {
                string[] lines = File.ReadAllLines(FilePath);
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "") continue;

                    string[] p = lines[i].Split('|');
                    if (p.Length != 8) continue;   // سطر تالف نتجاهله

                    int id = int.Parse(p[0]);
                    Member m = new Member(id, p[1], p[2],
                                          int.Parse(p[3]), int.Parse(p[4]),
                                          bool.Parse(p[5]), int.Parse(p[6]));
                    m.StartDate = DateTime.ParseExact(p[7], "yyyy-MM-dd HH:mm:ss",
                                                      CultureInfo.InvariantCulture);

                    Members.AddLast(m);

                    // نكمل الترقيم بعد أكبر رقم موجود
                    if (id >= NextId) NextId = id + 1;
                }
            }
            catch (Exception)
            {
                // لو الملف تالف نبدأ من الأول
            }
        }
    }
}