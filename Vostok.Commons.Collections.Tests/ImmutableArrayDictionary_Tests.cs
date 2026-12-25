using System;
using System.Collections.Generic;
using FluentAssertions;
using NUnit.Framework;
using Dict = Vostok.Commons.Collections.ImmutableArrayDictionary<string, string>;

// ReSharper disable ReturnValueOfPureMethodIsNotUsed

namespace Vostok.Commons.Collections.Tests
{
    [TestFixture]
    internal class ImmutableArrayDictionary_Tests
    {
        [Test]
        public void Empty_instance_should_not_contain_any_values()
        {
            Dict.Empty.Should().BeEmpty();
        }

        [Test]
        public void Empty_instance_should_have_zero_count()
        {
            Dict.Empty.Count.Should().Be(0);
        }

        [Test]
        public void Should_be_able_to_add_a_value_to_empty_instance()
        {
            var dictionary = Dict.Empty.Set("k", "v");

            dictionary.Count.Should().Be(1);
            dictionary["k"].Should().Be("v");
        }

        [Test]
        public void Should_not_modify_empty_instance_when_deriving_from_it()
        {
            Dict.Empty.Set("k", "v");

            Dict.Empty.Should().BeEmpty();

            Dict.Empty.Count.Should().Be(0);
        }

        [Test]
        public void Should_use_provided_equality_comparer_when_comparing_keys()
        {
            var dictionary = new Dict(1, StringComparer.OrdinalIgnoreCase)
                .Set("key", "value")
                .Set("KEY", "value");

            dictionary.Should().HaveCount(1);

            dictionary.Keys.Should().Equal("key");
        }

        [Test]
        public void Set_should_be_able_to_expand_beyond_initial_capacity()
        {
            var dictionary = new Dict(1)
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3")
                .Set("k4", "v4")
                .Set("k5", "v5");

            dictionary.Count.Should().Be(5);

            dictionary.Keys.Should().Equal("k1", "k2", "k3", "k4", "k5");
        }

        [Test]
        public void Set_should_return_same_instance_when_replacing_a_value_with_same_value()
        {
            var dictionaryBefore = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3");

            var dictionaryAfter = dictionaryBefore.Set("k2", "v2");

            dictionaryAfter.Should().BeSameAs(dictionaryBefore);
        }

        [Test]
        public void Set_should_replace_existing_value_when_provided_with_a_different_value()
        {
            var dictionaryBefore = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3");

            var dictionaryAfter = dictionaryBefore.Set("k2", "vx");

            dictionaryAfter.Should().NotBeSameAs(dictionaryBefore);
            dictionaryAfter.Count.Should().Be(3);
            dictionaryAfter["k1"].Should().Be("v1");
            dictionaryAfter["k2"].Should().Be("vx");
            dictionaryAfter["k3"].Should().Be("v3");
        }

        [Test]
        public void Set_should_not_overwrite_existing_value_when_it_is_explicitly_prohibited()
        {
            var dictionaryBefore = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3");

            var dictionaryAfter = dictionaryBefore.Set("k2", "vx", false);

            dictionaryAfter.Should().BeSameAs(dictionaryBefore);
        }

        [Test]
        public void SetUnsafe_should_replace_existing_value_when_provided_with_a_different_value()
        {
            var dictionary = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3");

            dictionary.SetUnsafe("k2", "vx", true);

            dictionary["k2"].Should().Be("vx");
            dictionary.Count.Should().Be(3);
        }

        [Test]
        public void SetUnsafe_should_not_replace_existing_value_when_provided_with_a_different_value_and_overwrite_flag_is_false()
        {
            var dictionary = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3");

            dictionary.SetUnsafe("k2", "vx", false);

            dictionary["k2"].Should().Be("v2");
            dictionary.Count.Should().Be(3);
        }

        [Test]
        public void AppendUnsafe_should_not_replace_existing_value_and_add_a_new_one()
        {
            var dictionary = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3");

            dictionary.AppendUnsafe("k2", "vx");

            dictionary.Count.Should().Be(4);
            dictionary.Keys.Should().BeEquivalentTo("k1", "k2", "k3", "k2");
        }

        [Test]
        public void Set_should_not_modify_base_instance_when_deriving_from_it_by_replacing_existing_value()
        {
            var dictionaryBefore = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3");

            var dictionaryAfter = dictionaryBefore.Set("k2", "vx");

            dictionaryAfter.Should().NotBeSameAs(dictionaryBefore);
            dictionaryBefore.Count.Should().Be(3);
            dictionaryBefore["k1"].Should().Be("v1");
            dictionaryBefore["k2"].Should().Be("v2");
            dictionaryBefore["k3"].Should().Be("v3");
        }

        [Test]
        public void Set_should_be_able_to_grow_new_instance_when_adding_unique_keys_without_spoiling_base_instance()
        {
            var dictionary = new Dict(0);

            for (var i = 0; i < 100; i++)
            {
                var newKey = "key-" + i;
                var newValue = "value-" + i;
                var newDictionary = dictionary.Set(newKey, newValue);

                newDictionary.Should().NotBeSameAs(dictionary);
                newDictionary.Count.Should().Be(i + 1);
                newDictionary[newKey].Should().Be(newValue);

                dictionary.Count.Should().Be(i);
                dictionary.ContainsKey(newKey).Should().BeFalse();
                dictionary = newDictionary;
            }
        }

        [Test]
        public void AppendUnsafe_should_be_able_to_grow_instance_when_adding_unique_keys()
        {
            var dictionary = new Dict(0);

            for (var i = 0; i < 100; i++)
            {
                var newKey = "key-" + i;
                var newValue = "value-" + i;
                dictionary.AppendUnsafe(newKey, newValue);

                dictionary.Count.Should().Be(i + 1);
                dictionary[newKey].Should().Be(newValue);
            }
        }

        [Test]
        public void Set_should_correctly_handle_forking_multiple_instances_from_a_single_base()
        {
            var dictionaryBefore = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3");

            var dictionaryAfter1 = dictionaryBefore.Set("k4", "v4-1");
            var dictionaryAfter2 = dictionaryBefore.Set("k4", "v4-2");

            dictionaryBefore.Count.Should().Be(3);
            dictionaryBefore.ContainsKey("k4").Should().BeFalse();

            dictionaryAfter1.Should().NotBeSameAs(dictionaryBefore);
            dictionaryAfter1.Count.Should().Be(4);
            dictionaryAfter1["k4"].Should().Be("v4-1");

            dictionaryAfter2.Should().NotBeSameAs(dictionaryBefore);
            dictionaryAfter2.Should().NotBeSameAs(dictionaryAfter1);
            dictionaryAfter2.Count.Should().Be(4);
            dictionaryAfter2["k4"].Should().Be("v4-2");
        }

        [Test]
        public void Remove_should_correctly_remove_first_value()
        {
            var dictionaryBefore = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3")
                .Set("k4", "v4")
                .Set("k5", "v5");

            var dictionaryAfter = dictionaryBefore.Remove("k1");

            dictionaryAfter.Should().NotBeSameAs(dictionaryBefore);
            dictionaryAfter.Should().HaveCount(4);
            dictionaryAfter.ContainsKey("k1").Should().BeFalse();
        }

        [Test]
        public void Remove_should_correctly_remove_last_value()
        {
            var dictionaryBefore = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3")
                .Set("k4", "v4")
                .Set("k5", "v5");

            var dictionaryAfter = dictionaryBefore.Remove("k5");

            dictionaryAfter.Should().NotBeSameAs(dictionaryBefore);
            dictionaryAfter.Should().HaveCount(4);
            dictionaryAfter.ContainsKey("k5").Should().BeFalse();
        }

        [Test]
        public void Remove_should_correctly_remove_a_value_from_the_middle()
        {
            var dictionaryBefore = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3")
                .Set("k4", "v4")
                .Set("k5", "v5");

            var dictionaryAfter = dictionaryBefore.Remove("k3");

            dictionaryAfter.Should().NotBeSameAs(dictionaryBefore);
            dictionaryAfter.Should().HaveCount(4);
            dictionaryAfter.ContainsKey("k3").Should().BeFalse();
        }

        [Test]
        public void Remove_should_correctly_remove_the_only_value_in_collection()
        {
            var dictionaryBefore = Dict.Empty
                .Set("k1", "v1");

            var dictionaryAfter = dictionaryBefore.Remove("k1");

            dictionaryAfter.Should().NotBeSameAs(dictionaryBefore);
            dictionaryAfter.Count.Should().Be(0);
            dictionaryAfter.Should().BeEmpty();
        }

        [Test]
        public void Remove_should_return_same_instance_when_removing_a_value_which_is_not_present()
        {
            var dictionaryBefore = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3")
                .Set("k4", "v4")
                .Set("k5", "v5");

            var dictionaryAfter = dictionaryBefore.Remove("k6");

            dictionaryAfter.Should().BeSameAs(dictionaryBefore);
        }

        [Test]
        public void Remove_should_not_spoil_base_insance()
        {
            var dictionaryBefore = Dict.Empty
                .Set("k1", "v1")
                .Set("k2", "v2")
                .Set("k3", "v3")
                .Set("k4", "v4")
                .Set("k5", "v5");

            dictionaryBefore.Remove("k1");
            dictionaryBefore.Remove("k2");
            dictionaryBefore.Remove("k3");
            dictionaryBefore.Remove("k4");
            dictionaryBefore.Remove("k5");

            dictionaryBefore.Should().HaveCount(5);
            dictionaryBefore["k1"].Should().Be("v1");
            dictionaryBefore["k2"].Should().Be("v2");
            dictionaryBefore["k3"].Should().Be("v3");
            dictionaryBefore["k4"].Should().Be("v4");
            dictionaryBefore["k5"].Should().Be("v5");
        }

        [Test]
        public void Indexer_should_throw_an_exception_when_dictionary_is_empty()
        {
            Action action = () => Dict.Empty["name"].GetHashCode();

            var error = action.Should().Throw<KeyNotFoundException>().Which;

            Console.Out.WriteLine(error);
        }

        [Test]
        public void Indexer_should_return_null_when_value_with_given_key_does_not_exist()
        {
            var dictionary = Dict.Empty
                .Set("key1", "value1")
                .Set("key2", "value2");

            Action action = () => dictionary["key3"].GetHashCode();

            var error = action.Should().Throw<KeyNotFoundException>().Which;

            Console.Out.WriteLine(error);
        }

        [Test]
        public void Indexer_should_return_correct_values_for_existing_keys()
        {
            var dictionary = Dict.Empty
                .Set("key1", "value1")
                .Set("key2", "value2");

            dictionary["key1"].Should().Be("value1");
            dictionary["key2"].Should().Be("value2");
        }

        [Test]
        public void Indexer_should_use_provided_key_comparer_when_comparing_keys()
        {
            var dictionary = new Dict(StringComparer.OrdinalIgnoreCase)
                .Set("name", "value1")
                .Set("NAME", "value2");

            dictionary["name"].Should().Be("value2");
        }

        [Test]
        public void Copy_constructor_should_copy_all_pairs_from_source()
        {
            var source = new Dict(16)
                .Set("a", "b")
                .Set("c", "d")
                .Set("e", "f");

            var copy = new Dict(source);

            copy.Should().Equal(source);
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(16)]
        public void SetUnsafe_owned_storage_should_reuse_instance_across_growth_and_overwrites(int capacity)
        {
            var dictionary = new Dict(capacity, StringComparer.OrdinalIgnoreCase);
            var shared = false;
            for (var i = 0; i < 40; i++)
                dictionary.SetUnsafe("key" + i, "value" + i, true, ref shared).Should().BeSameAs(dictionary);

            dictionary.SetUnsafe("KEY0", "updated", true, ref shared).Should().BeSameAs(dictionary);

            shared.Should().BeFalse();
            dictionary.Count.Should().Be(40);
            dictionary["key0"].Should().Be("updated");
            for (var i = 1; i < 40; i++)
                dictionary["key" + i].Should().Be("value" + i);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void SetUnsafe_no_op_should_preserve_instance_value_reference_and_sharing(bool shared)
        {
            var initiallyShared = shared;
            var original = new string('x', 3);
            var dictionary = new ImmutableArrayDictionary<string, object>(4, StringComparer.OrdinalIgnoreCase);
            dictionary.AppendUnsafe("key", original);

            dictionary.SetUnsafe("KEY", new string('x', 3), true, ref shared).Should().BeSameAs(dictionary);
            dictionary.SetUnsafe("KEY", new CallbackValue(() => throw new InvalidOperationException(), false), false, ref shared)
                .Should().BeSameAs(dictionary);

            dictionary.Count.Should().Be(1);
            dictionary["key"].Should().BeSameAs(original);
            shared.Should().Be(initiallyShared);
        }

        [TestCase(4, false, true)]
        [TestCase(1, false, false)]
        [TestCase(4, true, false)]
        public void SetUnsafe_shared_storage_should_preserve_forks_and_recover_ownership(int capacity, bool occupiedTail, bool remainsShared)
        {
            var snapshot = new Dict(capacity).Set("key", "old");
            var fork = occupiedTail ? snapshot.Set("added", "fork") : null;
            var shared = true;

            var updated = snapshot.SetUnsafe("added", "new", true, ref shared);

            updated.Should().NotBeSameAs(snapshot);
            updated.Count.Should().Be(2);
            updated["added"].Should().Be("new");
            shared.Should().Be(remainsShared);
            snapshot.Count.Should().Be(1);
            snapshot.ContainsKey("added").Should().BeFalse();

            var beforeOverwrite = updated;
            updated = updated.SetUnsafe("key", "changed", true, ref shared);
            if (remainsShared)
            {
                updated.Should().NotBeSameAs(beforeOverwrite);
                beforeOverwrite["key"].Should().Be("old");
            }
            else
                updated.Should().BeSameAs(beforeOverwrite);

            shared.Should().BeFalse();
            updated.SetUnsafe("key", "changed again", true, ref shared).Should().BeSameAs(updated);
            updated["key"].Should().Be("changed again");
            snapshot["key"].Should().Be("old");
            if (fork != null)
            {
                fork["key"].Should().Be("old");
                fork["added"].Should().Be("fork");
            }
        }

        [TestCase(12)]
        [TestCase(24)]
        [TestCase(36)]
        public void SetUnsafe_should_preserve_published_versions_across_growth_and_overwrites(int count)
        {
            var initial = new Dict(16);
            var dictionary = initial;
            var shared = true;
            for (var i = 0; i < count; i++)
                dictionary = dictionary.SetUnsafe("key" + i, "value", true, ref shared);
            var populated = dictionary;
            shared = true;

            dictionary = dictionary.SetUnsafe("key0", "updated", true, ref shared);
            dictionary = dictionary.SetUnsafe("key1", "also updated", true, ref shared);
            dictionary = dictionary.SetUnsafe("later", "added", true, ref shared);

            initial.Should().BeEmpty();
            populated.Count.Should().Be(count);
            populated["key0"].Should().Be("value");
            populated["key1"].Should().Be("value");
            populated.ContainsKey("later").Should().BeFalse();
            dictionary.Count.Should().Be(count + 1);
            dictionary["key0"].Should().Be("updated");
            dictionary["key1"].Should().Be("also updated");
            dictionary["later"].Should().Be("added");
        }

        [TestCase("hash", false)]
        [TestCase("hash", true)]
        [TestCase("key", false)]
        [TestCase("key", true)]
        [TestCase("value", false)]
        public void SetUnsafe_should_copy_storage_published_by_a_comparison_callback(string hook, bool append)
        {
            var comparer = new CallbackComparer();
            var dictionary = new ImmutableArrayDictionary<string, object>(1, comparer);
            dictionary.AppendUnsafe("key", "old");
            var original = dictionary;
            ImmutableArrayDictionary<string, object> snapshot = null;
            var shared = false;
            var calls = 0;
            Action publish = () => { calls++; snapshot = dictionary; shared = true; };
            if (hook == "hash") comparer.OnHash = publish;
            if (hook == "key") comparer.OnEquals = publish;
            object value = hook == "value" ? (object)new CallbackValue(publish, false) : "updated";

            dictionary = dictionary.SetUnsafe(append ? "added" : "KEY", value, true, ref shared);

            // Lookups also invoke the comparer. Check the update's callback count first,
            // then disable callbacks so assertions do not publish additional versions.
            calls.Should().Be(1);
            comparer.OnHash = comparer.OnEquals = null;
            snapshot.Should().BeSameAs(original);
            snapshot.Count.Should().Be(1);
            snapshot["key"].Should().Be("old");
            snapshot.ContainsKey("added").Should().BeFalse();
            dictionary.Should().NotBeSameAs(snapshot);
            dictionary.Count.Should().Be(append ? 2 : 1);
            dictionary[append ? "added" : "key"].Should().BeSameAs(value);
            shared.Should().BeFalse();
        }

        [Test]
        public void SetUnsafe_no_op_should_keep_storage_shared_if_equals_published_a_snapshot()
        {
            var dictionary = new ImmutableArrayDictionary<string, object>(4);
            dictionary.AppendUnsafe("key", "old");
            var snapshot = dictionary;
            var shared = false;
            var equalValue = new CallbackValue(() => shared = true, true);

            dictionary.SetUnsafe("key", equalValue, true, ref shared).Should().BeSameAs(snapshot);

            shared.Should().BeTrue();
            dictionary["key"].Should().Be("old");
            dictionary = dictionary.SetUnsafe("key", "new", true, ref shared);
            snapshot["key"].Should().Be("old");
            dictionary["key"].Should().Be("new");
            shared.Should().BeFalse();
        }

        private sealed class CallbackComparer : IEqualityComparer<string>
        {
            public Action OnHash;
            public Action OnEquals;
            public int GetHashCode(string value) { OnHash?.Invoke(); return 0; }
            public bool Equals(string x, string y) { OnEquals?.Invoke(); return StringComparer.OrdinalIgnoreCase.Equals(x, y); }
        }

        private sealed class CallbackValue
        {
            private readonly Action callback;
            private readonly bool equal;
            public CallbackValue(Action callback, bool equal) { this.callback = callback; this.equal = equal; }
            public override bool Equals(object obj) { callback(); return equal; }
            public override int GetHashCode() => 0;
        }
    }
}
