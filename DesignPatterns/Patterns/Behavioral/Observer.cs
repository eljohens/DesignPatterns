using System;
using System.Collections.Generic;

    // ----------------------------------------
    // Observer interface (contract for all subscribers)
    // ----------------------------------------
    public interface ISubscriber
    {
        void Update(string videoTitle);
    }

    // ----------------------------------------
    // Subject interface (contract for channels)
    // ----------------------------------------
    public interface IChannel
    {
        void Subscribe(ISubscriber subscriber);
        void Unsubscribe(ISubscriber subscriber);
        void NotifySubscribers();
    }

    // ----------------------------------------
    // Concrete Subject (YouTube Channel)
    // ----------------------------------------
    public class YouTubeChannel : IChannel
    {
        private readonly List<ISubscriber> _subscribers = new();
        private string _latestVideo;

        public void UploadVideo(string title)
        {
            _latestVideo = title;
            Console.WriteLine($"\nChannel uploaded a new video: '{_latestVideo}'");
            NotifySubscribers();
        }

        public void Subscribe(ISubscriber subscriber)
        {
            _subscribers.Add(subscriber);
            Console.WriteLine("New subscriber added.");
        }

        public void Unsubscribe(ISubscriber subscriber)
        {
            _subscribers.Remove(subscriber);
            Console.WriteLine("Subscriber removed.");
        }

        public void NotifySubscribers()
        {
            foreach (var subscriber in _subscribers)
                subscriber.Update(_latestVideo);
        }
    }

    // ----------------------------------------
    // Concrete Observer (Subscriber)
    // ----------------------------------------
    public class YouTubeSubscriber : ISubscriber
    {
        private readonly string _name;

        public YouTubeSubscriber(string name)
        {
            _name = name;
        }

        public void Update(string videoTitle)
        {
            Console.WriteLine($"{_name} received notification: New video '{videoTitle}'");
        }
    }

    // ----------------------------------------
    // Demonstration
    // ----------------------------------------
    public class Observer
    {
        public static void Demonstration()
        {
            Console.WriteLine("Behavioral -> Observer Pattern");
            Console.WriteLine();

            var channel = new YouTubeChannel();

            var sub1 = new YouTubeSubscriber("Alice");
            var sub2 = new YouTubeSubscriber("Bob");
            var sub3 = new YouTubeSubscriber("Charlie");

            // Subscribers join the channel
            channel.Subscribe(sub1);
            channel.Subscribe(sub2);
            channel.Subscribe(sub3);

            // Channel uploads a video -> all subscribers notified
            channel.UploadVideo("Design Patterns in C#");

            // One subscriber leaves
            channel.Unsubscribe(sub2);

            // Another video -> only remaining subscribers notified
            channel.UploadVideo("Observer Pattern Explained!");
        }
    }

