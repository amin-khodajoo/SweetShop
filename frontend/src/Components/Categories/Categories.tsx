const categories = [
  {
    id: 1,
    title: "کیک و شیرینی",
    image: "/images/categories/cakes.jpg",
  },
  {
    id: 2,
    title: "دسر و شکلات",
    image: "/images/categories/desserts.jpg",
  },
  {
    id: 3,
    title: "کوکی و بیسکویت",
    image: "/images/categories/cookies.jpg",
  },
];

export default function Categories() {
  return (
    <section className="w-full bg-[#F5EFE5] px-5 py-14 md:px-8 md:py-20">
      <div className="mx-auto max-w-7xl">
        <div className="mb-8 text-center md:mb-12">
          <span className="text-sm text-[#B69A68]">EXPLORE OUR COLLECTION</span>

          <h2 className="mt-3 text-2xl font-bold text-[#261916] md:text-3xl">
            دسته‌بندی محصولات
          </h2>
        </div>

        <div className="grid grid-cols-1 gap-5 sm:grid-cols-2 md:grid-cols-3 md:gap-7">
          {categories.map((category) => (
            <div
              key={category.id}
              className="group relative h-64 overflow-hidden rounded-2xl md:h-72"
            >
              <img
                src={category.image}
                alt={category.title}
                className="h-full w-full object-cover transition duration-500 group-hover:scale-105"
              />

              <div className="absolute inset-0 bg-gradient-to-t from-[#261916]/80 to-transparent" />

              <h3 className="absolute bottom-6 right-6 text-xl font-bold text-[#F5EFE5]">
                {category.title}
              </h3>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}
